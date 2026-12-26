using Microsoft.Extensions.Logging.Abstractions;
using Sasd.Pims.Application.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Sasd.Pims.Application.Projects;
using Sasd.Pims.Domain.Projects;
using Sasd.Pims.Infrastructure.Persistence;
using Xunit;

namespace Sasd.Pims.IntegrationTests;

public sealed class SqliteProjectPersistenceTests
{
    private static readonly DateTimeOffset Now = new(2026, 8, 19, 14, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task CleanDatabaseMigratesToCurrentSchema()
    {
        await using var database = await SqliteTestDatabase.CreateAsync(TestContext.Current.CancellationToken);

        await using var context = database.Factory.CreateDbContext();
        var appliedMigrations = await context.Database
            .GetAppliedMigrationsAsync(TestContext.Current.CancellationToken);

        Assert.Contains("202608190001_InitialProject", appliedMigrations);
        Assert.Contains("202608200001_ProjectCatalog", appliedMigrations);
        Assert.Contains("202608200002_ProjectSteering", appliedMigrations);
        Assert.Contains("202608200003_RequirementsAndTypedReferences", appliedMigrations);
        Assert.True(File.Exists(database.DatabasePath));
    }

    [Fact]
    public async Task ProjectRoundTripSurvivesCompleteContextReconstruction()
    {
        await using var database = await SqliteTestDatabase.CreateAsync(TestContext.Current.CancellationToken);
        var project = Project.Create(Guid.NewGuid(), "SQLITE-DEMO", "SQLite demo", "Synthetic", Now);

        var writeRepository = new SqliteProjectRepository(database.Factory);
        var writeResult = await writeRepository.AddAsync(project, TestContext.Current.CancellationToken);

        var reconstructedFactory = new PimsDbContextFactory(database.DatabasePath, pooling: false);
        var readRepository = new SqliteProjectRepository(reconstructedFactory);
        var loaded = await readRepository.GetByIdAsync(project.Id, TestContext.Current.CancellationToken);

        Assert.Equal(ProjectWriteResult.Saved, writeResult);
        Assert.NotNull(loaded);
        Assert.Equal(project.Id, loaded.Id);
        Assert.Equal(project.Key, loaded.Key);
        Assert.Equal(project.Name, loaded.Name);
        Assert.Equal(project.ShortDescription, loaded.ShortDescription);
        Assert.Equal(project.CreatedAtUtc, loaded.CreatedAtUtc);
        Assert.Equal(project.ModifiedAtUtc, loaded.ModifiedAtUtc);
        Assert.Equal(project.Revision, loaded.Revision);
    }

    [Fact]
    public async Task CompleteProjectMasterDataAndTagsSurviveRoundTrip()
    {
        await using var database = await SqliteTestDatabase.CreateAsync(TestContext.Current.CancellationToken);
        var project = Project.Create(Guid.NewGuid(), "CATALOG", "Catalog", "Short", "Goal", "Benefit",
            "SOFTWARE", "INTERNAL", "Team", ["desktop", "local"], Now);
        var repository = new SqliteProjectRepository(database.Factory);

        Assert.Equal(ProjectWriteResult.Saved,
            await repository.AddAsync(project, TestContext.Current.CancellationToken));
        var loaded = await repository.GetByIdAsync(project.Id, TestContext.Current.CancellationToken);

        Assert.Equal("Goal", loaded?.Goal);
        Assert.Equal("SOFTWARE", loaded?.ProjectType);
        Assert.Equal(["desktop", "local"], loaded?.Tags);
    }

    [Fact]
    public async Task SteeringAndBlockerResolutionSurviveCompleteReconstruction()
    {
        await using var database = await SqliteTestDatabase.CreateAsync(TestContext.Current.CancellationToken);
        var project = Project.Create(Guid.NewGuid(), "STEERING", "Steering", null, Now);
        project.UpdateSteering(ProjectPhase.Execution, ActivityState.Paused, new DateOnly(2026, 9, 15),
            Now.AddDays(-7), Now.AddDays(7), Now.AddMinutes(1));
        var projects = new SqliteProjectRepository(database.Factory);
        var blockers = new SqliteProjectBlockerRepository(database.Factory);
        await projects.AddAsync(project, TestContext.Current.CancellationToken);
        var blocker = ProjectBlocker.Create(Guid.NewGuid(), project.Id, "External decision", "Waiting",
            Now.AddMinutes(2));
        await blockers.AddAsync(blocker, TestContext.Current.CancellationToken);
        blocker.Resolve(Now.AddMinutes(3), "Approved");
        Assert.True(await blockers.ResolveAsync(blocker, TestContext.Current.CancellationToken));

        var reopenedFactory = new PimsDbContextFactory(database.DatabasePath, pooling: false);
        var loaded = await new SqliteProjectRepository(reopenedFactory).GetByIdAsync(project.Id,
            TestContext.Current.CancellationToken);
        var history = await new SqliteProjectBlockerRepository(reopenedFactory).ListByProjectAsync(project.Id,
            TestContext.Current.CancellationToken);

        Assert.Equal(ProjectPhase.Execution, loaded?.Phase);
        Assert.Equal(ActivityState.Paused, loaded?.ActivityState);
        Assert.Equal(new DateOnly(2026, 9, 15), loaded?.TargetDate);
        Assert.Equal("Approved", Assert.Single(history).ResolutionNote);
    }

    [Fact]
    public async Task Version010DatabaseMigratesToSteeringWithoutDataLoss()
    {
        await using var database = await SqliteTestDatabase.CreateUnmigratedAsync();
        var existingId = Guid.NewGuid();
        await using (var context = database.Factory.CreateDbContext())
        {
            // Build the accepted 0.1 physical schema explicitly so the test cannot accidentally use 0.2 metadata.
            await context.Database.ExecuteSqlRawAsync("""
                CREATE TABLE "__EFMigrationsHistory" (
                    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                    "ProductVersion" TEXT NOT NULL
                );
                INSERT INTO "__EFMigrationsHistory" VALUES ('202608190001_InitialProject', '10.0.10');
                INSERT INTO "__EFMigrationsHistory" VALUES ('202608200001_ProjectCatalog', '10.0.10');
                CREATE TABLE "Projects" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY,
                    "Key" TEXT NOT NULL, "Name" TEXT NOT NULL, "ShortDescription" TEXT NULL,
                    "CreatedAtUtc" TEXT NOT NULL, "ModifiedAtUtc" TEXT NOT NULL, "Revision" INTEGER NOT NULL,
                    "Benefit" TEXT NULL, "Goal" TEXT NULL, "IsArchived" INTEGER NOT NULL DEFAULT 0,
                    "ProjectArea" TEXT NULL, "ProjectType" TEXT NULL, "Responsibility" TEXT NULL
                );
                CREATE UNIQUE INDEX "IX_Projects_Key" ON "Projects" ("Key");
                CREATE TABLE "ProjectTags" (
                    "ProjectId" TEXT NOT NULL, "Value" TEXT COLLATE NOCASE NOT NULL,
                    CONSTRAINT "PK_ProjectTags" PRIMARY KEY ("ProjectId", "Value"),
                    CONSTRAINT "FK_ProjectTags_Projects_ProjectId" FOREIGN KEY ("ProjectId")
                        REFERENCES "Projects" ("Id") ON DELETE CASCADE
                );
                """, TestContext.Current.CancellationToken);
            await context.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO Projects (Id, Key, Name, ShortDescription, Goal, Benefit, ProjectType,
                    ProjectArea, Responsibility, IsArchived, CreatedAtUtc, ModifiedAtUtc, Revision)
                VALUES ({existingId}, {"V010"}, {"Existing 0.1"}, {"Preserve"}, {"Goal"}, {"Benefit"},
                    {"SOFTWARE"}, {"INTERNAL"}, {"Team"}, {false}, {Now}, {Now}, {1})
                """, TestContext.Current.CancellationToken);
        }

        await new DatabaseMigrator(database.Factory).MigrateAsync(
            Path.Combine(database.RootPath, "migration-backups"), "0.2.0", TestContext.Current.CancellationToken);
        var projects = new SqliteProjectRepository(database.Factory);
        var existing = await projects.GetByIdAsync(existingId, TestContext.Current.CancellationToken);
        var added = Project.Create(Guid.NewGuid(), "V020", "New 0.2", null, Now.AddMinutes(1));
        added.UpdateSteering(ProjectPhase.Preparation, ActivityState.Active, null, null, null, Now.AddMinutes(2));
        Assert.Equal(ProjectWriteResult.Saved,
            await projects.AddAsync(added, TestContext.Current.CancellationToken));

        var reopened = new SqliteProjectRepository(new PimsDbContextFactory(database.DatabasePath, pooling: false));
        Assert.Equal("Preserve", existing?.ShortDescription);
        Assert.Equal(ProjectPhase.Idea, existing?.Phase);
        Assert.Equal(ActivityState.NotStarted, existing?.ActivityState);
        Assert.Equal(ProjectPhase.Preparation, (await reopened.GetByIdAsync(added.Id,
            TestContext.Current.CancellationToken))?.Phase);
        Assert.Single(Directory.GetFiles(Path.Combine(database.RootPath, "migration-backups"), "*.zip"));
    }

    [Fact]
    public async Task StaleRepositoryUpdateCannotOverwriteNewerRevision()
    {
        await using var database = await SqliteTestDatabase.CreateAsync(TestContext.Current.CancellationToken);
        var repository = new SqliteProjectRepository(database.Factory);
        var original = Project.Create(Guid.NewGuid(), "CONFLICT", "Original", null, Now);
        await repository.AddAsync(original, TestContext.Current.CancellationToken);
        var firstEditor = await repository.GetByIdAsync(original.Id, TestContext.Current.CancellationToken);
        var staleEditor = await repository.GetByIdAsync(original.Id, TestContext.Current.CancellationToken);
        firstEditor!.UpdateDetails("First", null, Now.AddMinutes(1));
        staleEditor!.UpdateDetails("Stale", null, Now.AddMinutes(2));

        var firstResult = await repository.UpdateAsync(firstEditor, 1, TestContext.Current.CancellationToken);
        var staleResult = await repository.UpdateAsync(staleEditor, 1, TestContext.Current.CancellationToken);
        var loaded = await repository.GetByIdAsync(original.Id, TestContext.Current.CancellationToken);

        Assert.Equal(ProjectWriteResult.Saved, firstResult);
        Assert.Equal(ProjectWriteResult.ConcurrencyConflict, staleResult);
        Assert.Equal("First", loaded?.Name);
        Assert.Equal(2, loaded?.Revision);
    }

    [Fact]
    public async Task Version001DatabaseMigratesWithoutProjectLossAndAcceptsNewDataAfterReopen()
    {
        await using var database = await SqliteTestDatabase.CreateUnmigratedAsync();
        var existingId = Guid.NewGuid();
        await using (var context = database.Factory.CreateDbContext())
        {
            // Recreate the accepted 0.0.1 physical schema and migration marker exactly. Using SQL here avoids
            // asking the current model to create columns that did not exist in the historical application.
            await context.Database.ExecuteSqlRawAsync("""
                CREATE TABLE "__EFMigrationsHistory" (
                    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                    "ProductVersion" TEXT NOT NULL
                );
                INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
                    VALUES ('202608190001_InitialProject', '10.0.10');
                CREATE TABLE "Projects" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_Projects" PRIMARY KEY,
                    "Key" TEXT NOT NULL,
                    "Name" TEXT NOT NULL,
                    "ShortDescription" TEXT NULL,
                    "CreatedAtUtc" TEXT NOT NULL,
                    "ModifiedAtUtc" TEXT NOT NULL,
                    "Revision" INTEGER NOT NULL
                );
                CREATE UNIQUE INDEX "IX_Projects_Key" ON "Projects" ("Key");
                """, TestContext.Current.CancellationToken);
            await context.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO Projects (Id, Key, Name, ShortDescription, CreatedAtUtc, ModifiedAtUtc, Revision)
                VALUES ({existingId}, {"P1-EXISTING"}, {"Existing"}, {"P1 data"}, {Now}, {Now}, {1})
                """, TestContext.Current.CancellationToken);
        }

        var backupDirectory = Path.Combine(database.RootPath, "migration-backups");
        await new DatabaseMigrator(database.Factory).MigrateAsync(backupDirectory, "0.1.0",
            TestContext.Current.CancellationToken);
        var repository = new SqliteProjectRepository(database.Factory);
        var existing = await repository.GetByIdAsync(existingId, TestContext.Current.CancellationToken);
        var added = Project.Create(Guid.NewGuid(), "NEW-01", "New", null, "Goal", null,
            null, null, null, ["new"], Now.AddMinutes(1));
        await repository.AddAsync(added, TestContext.Current.CancellationToken);

        var reopened = new SqliteProjectRepository(new PimsDbContextFactory(database.DatabasePath, pooling: false));
        var all = await reopened.ListAsync(TestContext.Current.CancellationToken);
        Assert.Equal("P1 data", existing?.ShortDescription);
        Assert.False(existing?.IsArchived);
        Assert.Equal(2, all.Count);
        Assert.Contains(all, project => project.Id == added.Id && project.Tags.SequenceEqual(["new"]));
        Assert.Single(Directory.GetFiles(backupDirectory, "*.zip"));
    }

    [Fact]
    public async Task DuplicateNormalisedKeyIsRejected()
    {
        await using var database = await SqliteTestDatabase.CreateAsync(TestContext.Current.CancellationToken);
        var repository = new SqliteProjectRepository(database.Factory);
        var first = Project.Create(Guid.NewGuid(), "DUPLICATE", "First", null, Now);
        var second = Project.Create(Guid.NewGuid(), "duplicate", "Second", null, Now.AddMinutes(1));

        var firstResult = await repository.AddAsync(first, TestContext.Current.CancellationToken);
        var secondResult = await repository.AddAsync(second, TestContext.Current.CancellationToken);

        Assert.Equal(ProjectWriteResult.Saved, firstResult);
        Assert.Equal(ProjectWriteResult.DuplicateKey, secondResult);
    }

    [Fact]
    public async Task MigratingCurrentDatabaseIsANonDestructiveNoOp()
    {
        await using var database = await SqliteTestDatabase.CreateAsync(TestContext.Current.CancellationToken);
        var repository = new SqliteProjectRepository(database.Factory);
        var project = Project.Create(Guid.NewGuid(), "MIGRATION-NOOP", "Migration no-op", null, Now);
        Assert.Equal(
            ProjectWriteResult.Saved,
            await repository.AddAsync(project, TestContext.Current.CancellationToken));

        await new DatabaseMigrator(database.Factory).MigrateAsync(cancellationToken: TestContext.Current.CancellationToken);
        var loaded = await repository.GetByIdAsync(project.Id, TestContext.Current.CancellationToken);

        Assert.NotNull(loaded);
        Assert.Equal(project.Id, loaded.Id);
    }

    /// <summary>PT-01: isolated product use cases and real SQLite, two similarly named projects.</summary>
    [Fact]
    public async Task ProductTransferCatalogPreservesIdentityRevisionAndArchiveIndependence()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var database = await SqliteTestDatabase.CreateAsync(ct);
        var repository = new SqliteProjectRepository(database.Factory);
        var failure = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
        var create = new CreateProject(repository, TimeProvider.System, failure);
        var list = new ListProjects(repository, failure);
        var load = new LoadProject(repository, failure);
        var edit = new UpdateProject(repository, TimeProvider.System, failure);
        var archive = new SetProjectArchiveState(repository, TimeProvider.System, failure);
        var first = await create.ExecuteAsync(new("TRANSFER-A", "Atlas Nord", "Synthetic A"), ct);
        var second = await create.ExecuteAsync(new("TRANSFER-B", "Atlas Nord Test", "Synthetic B"), ct);
        Assert.Equal(ProjectOperationStatus.Success, first.Status);
        Assert.Equal(ProjectOperationStatus.Success, second.Status);
        var a = first.Value!;
        var b = second.Value!;
        Assert.NotEqual(a.Id, b.Id);
        var matching = await list.ExecuteAsync(new ProjectCatalogFilter(SearchText: "Atlas"), ct);
        Assert.Equal(ProjectOperationStatus.Success, matching.Status);
        Assert.Equal(new[] { a.Id, b.Id }, matching.Value!.Select(row => row.Id));
        var selected = await load.ExecuteAsync(a.Id, ct);
        Assert.Equal(a.Id, selected.Value!.Id);
        var command = new UpdateProjectCommand(a.Id, a.Revision, "Atlas Nord updated", "Synthetic A", null,
            null, null, null, null, ["review"]);
        var updated = await edit.ExecuteAsync(command, ct);
        Assert.Equal(ProjectOperationStatus.Success, updated.Status);
        Assert.Equal(a.Revision + 1, updated.Value!.Revision);
        Assert.Equal(ProjectOperationStatus.Conflict, (await edit.ExecuteAsync(command with { Name = "Stale" }, ct)).Status);
        Assert.Equal(ProjectOperationStatus.Conflict, (await archive.ExecuteAsync(a.Id, a.Revision, true, ct)).Status);
        var archived = await archive.ExecuteAsync(a.Id, updated.Value.Revision, true, ct);
        Assert.Equal(ProjectOperationStatus.Success, archived.Status);
        Assert.True(archived.Value!.IsArchived);
        Assert.Equal(updated.Value.Revision + 1, archived.Value.Revision);
        Assert.Equal(a.ActivityState, archived.Value.ActivityState);
        Assert.Equal(a.Phase, archived.Value.Phase);
        Assert.Equal(b.Id, Assert.Single((await list.ExecuteAsync(new ProjectCatalogFilter(SearchText: "Atlas"), ct)).Value!).Id);
        var inclusive = await list.ExecuteAsync(new ProjectCatalogFilter(IncludeArchived: true, SearchText: "Atlas"), ct);
        Assert.Equal(2, inclusive.Value!.Count);
        Assert.Contains(inclusive.Value!, row => row.Id == a.Id && row.IsArchived);
        var reopened = new SqliteProjectRepository(new PimsDbContextFactory(database.DatabasePath, pooling: false));
        var persisted = await reopened.GetByIdAsync(a.Id, ct);
        Assert.True(persisted!.IsArchived);
        Assert.Equal("Atlas Nord updated", persisted.Name);
        Assert.Equal(archived.Value.Revision, persisted.Revision);
        var reactivated = await new SetProjectArchiveState(reopened, TimeProvider.System, failure)
            .ExecuteAsync(a.Id, persisted.Revision, false, ct);
        Assert.Equal(ProjectOperationStatus.Success, reactivated.Status);
        Assert.False(reactivated.Value!.IsArchived);
        Assert.Equal(a.Id, reactivated.Value.Id);
        Assert.Equal(persisted.Revision + 1, reactivated.Value.Revision);
        Assert.Equal(a.ActivityState, reactivated.Value.ActivityState);
        var untouched = await reopened.GetByIdAsync(b.Id, ct);
        Assert.Equal(b.Revision, untouched!.Revision);
        Assert.Equal(b.Name, untouched.Name);
        Assert.False(untouched.IsArchived);
    }

    /// <summary>PT-02: characterize a write exception before or after actual SQLite commit, not a production transport.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProductTransferLostReplyCannotBeInferredFromInfrastructureFailure(bool commitFirst)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var database = await SqliteTestDatabase.CreateAsync(ct);
        var real = new SqliteProjectRepository(database.Factory);
        var original = Project.Create(Guid.NewGuid(), "TRANSFER-LOSS", "Fictional project", null, Now);
        Assert.Equal(ProjectWriteResult.Saved, await real.AddAsync(original, ct));
        var failure = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
        var useCase = new SetProjectArchiveState(new ReplyLossRepository(real, commitFirst), TimeProvider.System, failure);
        var result = await useCase.ExecuteAsync(original.Id, original.Revision, true, ct);
        // Same reported state in both cases; prove the actual durable outcome independently.
        Assert.Equal(ProjectOperationStatus.InfrastructureFailure, result.Status);
        Assert.Null(result.Value);
        Assert.False(string.IsNullOrWhiteSpace(result.ErrorId));
        var reopened = new SqliteProjectRepository(new PimsDbContextFactory(database.DatabasePath, pooling: false));
        var actual = await reopened.GetByIdAsync(original.Id, ct);
        Assert.Equal(commitFirst, actual!.IsArchived);
        Assert.Equal(original.Revision + (commitFirst ? 1 : 0), actual.Revision);
    }

    private sealed class ReplyLossRepository(IProjectRepository inner, bool commitFirst) : IProjectRepository
    {
        public Task<ProjectWriteResult> AddAsync(Project project, CancellationToken ct) => inner.AddAsync(project, ct);
        public Task<Project?> GetByIdAsync(Guid id, CancellationToken ct) => inner.GetByIdAsync(id, ct);
        public Task<IReadOnlyList<Project>> ListAsync(CancellationToken ct) => inner.ListAsync(ct);
        public async Task<ProjectWriteResult> UpdateAsync(Project project, int expectedRevision, CancellationToken ct)
        {
            if (commitFirst)
            {
                var result = await inner.UpdateAsync(project, expectedRevision, ct);
                // No simulated loss unless the actual repository reported successful persistence.
                if (result != ProjectWriteResult.Saved) return result;
            }
            throw new IOException("Synthetic reply loss; no real user data.");
        }
    }

    private sealed class SqliteTestDatabase : IAsyncDisposable
    {
        private SqliteTestDatabase(string rootPath)
        {
            RootPath = rootPath;
            DatabasePath = Path.Combine(rootPath, "data", "pims.db");
            Factory = new PimsDbContextFactory(DatabasePath, pooling: false);
        }

        public string RootPath { get; }

        public string DatabasePath { get; }

        public PimsDbContextFactory Factory { get; }

        public static async Task<SqliteTestDatabase> CreateAsync(CancellationToken cancellationToken)
        {
            var database = await CreateUnmigratedAsync();
            await new DatabaseMigrator(database.Factory).MigrateAsync(cancellationToken: cancellationToken);
            return database;
        }

        public static Task<SqliteTestDatabase> CreateUnmigratedAsync()
        {
            var root = Path.Combine(Path.GetTempPath(), "SASD-PIMS", "tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "data"));
            return Task.FromResult(new SqliteTestDatabase(root));
        }

        public ValueTask DisposeAsync()
        {
            if (Directory.Exists(RootPath))
            {
                Directory.Delete(RootPath, recursive: true);
            }

            return ValueTask.CompletedTask;
        }
    }
}
