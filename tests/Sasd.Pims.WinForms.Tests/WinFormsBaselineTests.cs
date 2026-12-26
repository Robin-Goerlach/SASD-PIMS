using Microsoft.Extensions.Logging.Abstractions;
using System.Reflection;
using Sasd.Pims.Application.Diagnostics;
using Sasd.Pims.Application.Projects;
using Sasd.Pims.Domain.Projects;
using Sasd.Pims.Application.Requirements;
using Sasd.Pims.Domain.Requirements;
using Sasd.Pims.Application.Search;
using Sasd.Pims.Application.Traceability;
using Sasd.Pims.WinForms;
using Xunit;

namespace Sasd.Pims.WinForms.Tests;

public sealed class WinFormsBaselineTests
{
    public static TheoryData<float> DpiScaleFactors => new() { 1.0f, 1.25f, 1.5f, 2.0f };

    [Fact]
    public void EditorProvidesKeyboardOrderAccessibleNamesAndTextValidation()
    {
        RunInSta(() =>
        {
            using var form = CreateEditor();
            form.CreateControl();
            form.PerformLayout();

            var textBoxes = Descendants(form).OfType<TextBox>().OrderBy(control => control.TabIndex).ToArray();
            var save = Descendants(form).OfType<Button>().Single(button => button.Text == "&Speichern");
            var cancel = Descendants(form).OfType<Button>().Single(button => button.Text == "&Abbrechen");
            var validation = Descendants(form).OfType<Label>()
                .Single(label => label.AccessibleName == "Validierungsfehler");

            Assert.Equal(Enumerable.Range(0, 9), textBoxes.Select(control => control.TabIndex));
            Assert.All(textBoxes, control => Assert.False(string.IsNullOrWhiteSpace(control.AccessibleName)));
            Assert.Equal(10, save.TabIndex);
            Assert.Equal(11, cancel.TabIndex);
            Assert.Same(save, form.AcceptButton);
            Assert.Same(cancel, form.CancelButton);

            typeof(ProjectEditorForm)
                .GetMethod("SaveClicked", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(form, [save, EventArgs.Empty]);

            Assert.Contains("erforderlich", validation.Text, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(SystemColors.ControlText, validation.ForeColor);
        });
    }

    [Theory]
    [MemberData(nameof(DpiScaleFactors))]
    public void EditorLayoutRemainsContainedAtBaselineScaleFactors(float scaleFactor)
    {
        RunInSta(() =>
        {
            using var form = CreateEditor();
            form.ClientSize = form.MinimumSize;
            form.Scale(new SizeF(scaleFactor, scaleFactor));
            form.CreateControl();
            form.PerformLayout();

            AssertContained(form);
        });
    }

    [Fact]
    public void MainWindowCommandsExposeKeyboardMnemonicsAndAccessibleNames()
    {
        RunInSta(() =>
        {
            var repository = new EmptyProjectRepository();
            var failures = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
            var recovery = new NoOpRecoveryService();
            var blockers = new EmptyBlockerRepository();
            var requirements = new EmptyRequirementRepository();
            var references = new EmptyReferenceRepository();
            using var form = new MainForm(
                new CreateProject(repository, TimeProvider.System, failures),
                new LoadProject(repository, failures),
                new ListProjects(repository, failures),
                new UpdateProject(repository, TimeProvider.System, failures),
                new SetProjectArchiveState(repository, TimeProvider.System, failures),
                new UpdateProjectSteering(repository, TimeProvider.System, failures),
                new MarkProjectReviewed(repository, TimeProvider.System, failures),
                new ListProjectBlockers(blockers, failures),
                new AddProjectBlocker(repository, blockers, TimeProvider.System, failures),
                new ResolveProjectBlocker(blockers, TimeProvider.System, failures),
                new ListRequirements(requirements, failures),
                new CreateRequirement(repository, requirements, references, failures),
                new UpdateRequirement(requirements, references, failures),
                new ListExternalReferences(references, failures),
                new SaveExternalReference(repository, requirements, references, failures),
                new OpenExternalReference(references, new NoOpReferenceOpener(), failures),
                new ExportProject(repository, new NoOpExportWriter(), TimeProvider.System, failures),
                new(recovery, failures),
                new(recovery, failures),
                "synthetic.db",
                "synthetic-backups",
                "0.1.0");

            var buttons = Descendants(form).OfType<Button>().ToArray();
            Assert.All(buttons, button => Assert.Contains('&', button.Text));
            Assert.All(buttons, button => Assert.False(string.IsNullOrWhiteSpace(button.AccessibleName)));
            Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
        });
    }

    [Fact]
    public void SteeringAndHelpDialogsRemainKeyboardAndDpiAware()
    {
        RunInSta(() =>
        {
            var failures = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
            var project = Project.Create(Guid.NewGuid(), "UI", "UI test", null, DateTimeOffset.UtcNow.AddMinutes(-1));
            var repository = new SingleProjectRepository(project);
            using var steering = new ProjectSteeringForm(ProjectDto.FromDomain(project),
                new UpdateProjectSteering(repository, TimeProvider.System, failures),
                new MarkProjectReviewed(repository, TimeProvider.System, failures));
            using var help = new HelpForm();

            Assert.Equal(2, Descendants(steering).OfType<ComboBox>().Count());
            Assert.All(Descendants(steering).OfType<ComboBox>(), control =>
                Assert.False(string.IsNullOrWhiteSpace(control.AccessibleName)));
            Assert.Equal(AutoScaleMode.Dpi, steering.AutoScaleMode);
            Assert.Equal(AutoScaleMode.Dpi, help.AutoScaleMode);
            Assert.Contains("14 Kalendertagen", Descendants(help).OfType<TextBox>().Single().Text,
                StringComparison.Ordinal);
        });
    }

    [Fact]
    public void RequirementAndReferenceDialogsUseNativeAccessibleDpiControls()
    {
        RunInSta(() =>
        {
            var failures = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
            var projects = new EmptyProjectRepository();
            var requirements = new EmptyRequirementRepository();
            var references = new EmptyReferenceRepository();
            var create = new CreateRequirement(projects, requirements, references, failures);
            var update = new UpdateRequirement(requirements, references, failures);
            var saveReference = new SaveExternalReference(projects, requirements, references, failures);
            using var editor = new RequirementEditorForm(Guid.NewGuid(), create, update, []);
            using var referenceEditor = new ExternalReferenceEditorForm(Guid.NewGuid(), null, saveReference);

            Assert.Equal(AutoScaleMode.Dpi, editor.AutoScaleMode);
            Assert.Equal(AutoScaleMode.Dpi, referenceEditor.AutoScaleMode);
            Assert.All(Descendants(editor).Where(control => control is TextBox or ComboBox or DataGridView),
                control => Assert.False(string.IsNullOrWhiteSpace(control.AccessibleName)));
            Assert.All(Descendants(referenceEditor).OfType<Button>(),
                button => Assert.Contains('&', button.Text));
        });
    }

    [Fact]
    public void SearchAndTraceabilityViewsAreNativeKeyboardAccessibleAndDpiAware()
    {
        RunInSta(() =>
        {
            var projectId = Guid.NewGuid();
            using var search = new SearchForm(new SearchPims(new EmptySearchReader()),
                [new(projectId, "UI", "UI", null, null, ProjectPhase.Idea, ActivityState.Active, null,
                    ReviewFreshness.Current, DueDateIndication.Neutral, [], false)], projectId);
            using var traceability = new TraceabilityForm(projectId, new EmptyTraceabilityReader(projectId));
            Assert.Equal(AutoScaleMode.Dpi, search.AutoScaleMode);
            Assert.Equal(AutoScaleMode.Dpi, traceability.AutoScaleMode);
            Assert.All(Descendants(search).Where(control => control is TextBox or ComboBox or DataGridView),
                control => Assert.False(string.IsNullOrWhiteSpace(control.AccessibleName)));
            Assert.All(Descendants(search).OfType<Button>(), button => Assert.Contains('&', button.Text));
            Assert.Equal("Traceability-Baum", Descendants(traceability).OfType<TreeView>().Single().AccessibleName);
        });
    }

    /// <summary>PT-03 acceptance probe: an outstanding search must not repopulate a reset view.</summary>
    [Fact]
    public void ProductTransferSearchResetRejectsLateResult()
    {
        RunInSta(() =>
        {
            var reader = new DeferredSearchReader();
            using var form = new SearchForm(new SearchPims(reader), []);
            form.CreateControl();
            form.BindingContext = new BindingContext();
            var query = Descendants(form).OfType<TextBox>().Single();
            var grid = Descendants(form).OfType<DataGridView>().Single();
            query.Text = "Atlas";
            InvokeHandler(form, "SearchClicked");
            Assert.Single(reader.Requests);
            Assert.Equal("Atlas", reader.Requests[0].Query.Text);
            InvokeHandler(form, "ResetClicked");
            Assert.Equal(string.Empty, query.Text);
            Assert.Null(grid.DataSource);
            var id = Guid.NewGuid();
            reader.Requests[0].Reply.SetResult(new SearchPage(
                [new(SearchObjectType.Project, id, id, "PT-A", "Atlas", "PT-A", "Atlas", "Synthetic")], 1, false));
            // The async event handler posts to the STA. Drain queued messages without UI automation or sleeps tied to service timing.
            DrainMessages();
            Assert.True(grid.DataSource is null, "PT-03: a late response repopulated results after explicit reset.");
        });
    }

    /// <summary>PT-04 acceptance probe: the prior target must be unavailable during a new detail load.</summary>
    [Fact]
    public void ProductTransferSelectionDisablesOldActionWhileDetailsPending()
    {
        RunInSta(() =>
        {
            var first = Project.Create(Guid.NewGuid(), "PT-A", "Atlas Nord", null, DateTimeOffset.UtcNow);
            var second = Project.Create(Guid.NewGuid(), "PT-B", "Atlas Nord Test", null, DateTimeOffset.UtcNow);
            var repository = new DeferredDetailRepository(first, second);
            using var form = CreateMainForTransfer(repository);
            form.CreateControl();
            var list = Descendants(form).OfType<ListBox>().Single(box => box.AccessibleName == "Projektliste");
            var edit = Descendants(form).OfType<Button>().Single(button => button.AccessibleName == "Ausgewähltes Projekt bearbeiten");
            var archive = Descendants(form).OfType<Button>().Single(button => button.AccessibleName == "Projekt archivieren oder reaktivieren");
            var details = Descendants(form).OfType<Label>().Single(label => label.AccessibleName == "Projektdetails");
            var failure = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
            var rows = new ListProjects(repository, failure).ExecuteAsync().GetAwaiter().GetResult().Value!;
            list.Items.AddRange(rows.Cast<object>().ToArray());
            list.SelectedIndex = 0;
            DrainMessages();
            Assert.True(edit.Enabled);
            Assert.Contains(first.Key.Value, details.Text);
            list.SelectedIndex = 1;
            Assert.Equal(1, repository.DelayedReads);
            bool unsafeWhilePending = edit.Enabled || archive.Enabled;
            var displayedWhilePending = details.Text;
            repository.Reply.SetResult(second);
            // Complete the deliberately held request before asserting, avoiding pending callbacks on disposal.
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (!details.Text.Contains(second.Key.Value, StringComparison.Ordinal) && timeout.Elapsed < TimeSpan.FromSeconds(5))
            { System.Windows.Forms.Application.DoEvents(); Thread.Sleep(10); }
            Assert.Contains(second.Key.Value, details.Text);
            Assert.False(unsafeWhilePending,
                $"PT-04: old target command enabled while another selection loads; previous details: {displayedWhilePending.Split(Environment.NewLine)[0]}");
        });
    }

    private static void InvokeHandler(Form form, string name) =>
        form.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(form, [form, EventArgs.Empty]);

    private static void DrainMessages()
    {
        // Fixed bounded pump for local continuations; never waits on a real network or touches a live DB.
        for (var i = 0; i < 10; i++) { System.Windows.Forms.Application.DoEvents(); Thread.Sleep(10); }
    }

    private static MainForm CreateMainForTransfer(IProjectRepository repository)
    {
        var failures = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
        var recovery = new NoOpRecoveryService();
        var blockers = new EmptyBlockerRepository();
        var requirements = new EmptyRequirementRepository();
        var references = new EmptyReferenceRepository();
        return new MainForm(new CreateProject(repository, TimeProvider.System, failures),
            new LoadProject(repository, failures), new ListProjects(repository, failures),
            new UpdateProject(repository, TimeProvider.System, failures),
            new SetProjectArchiveState(repository, TimeProvider.System, failures),
            new UpdateProjectSteering(repository, TimeProvider.System, failures),
            new MarkProjectReviewed(repository, TimeProvider.System, failures),
            new ListProjectBlockers(blockers, failures), new AddProjectBlocker(repository, blockers, TimeProvider.System, failures),
            new ResolveProjectBlocker(blockers, TimeProvider.System, failures),
            new ListRequirements(requirements, failures), new CreateRequirement(repository, requirements, references, failures),
            new UpdateRequirement(requirements, references, failures), new ListExternalReferences(references, failures),
            new SaveExternalReference(repository, requirements, references, failures),
            new OpenExternalReference(references, new NoOpReferenceOpener(), failures),
            new ExportProject(repository, new NoOpExportWriter(), TimeProvider.System, failures),
            new(recovery, failures), new(recovery, failures), "synthetic.db", "synthetic-backups", "0.4.0");
    }

    private sealed class DeferredSearchReader : ISearchReader
    {
        public List<(SearchQuery Query, TaskCompletionSource<SearchPage> Reply)> Requests { get; } = [];
        public Task<SearchPage> SearchAsync(SearchQuery query, CancellationToken cancellationToken = default)
        {
            var reply = new TaskCompletionSource<SearchPage>();
            Requests.Add((query, reply));
            return reply.Task;
        }
    }

    private sealed class DeferredDetailRepository(Project first, Project second) : IProjectRepository
    {
        public TaskCompletionSource<Project?> Reply { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int DelayedReads { get; private set; }
        public Task<ProjectWriteResult> AddAsync(Project project, CancellationToken ct) => throw new NotSupportedException();
        public Task<Project?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            if (id == first.Id) return Task.FromResult<Project?>(first);
            if (id != second.Id) return Task.FromResult<Project?>(null);
            DelayedReads++;
            return Reply.Task;
        }
        public Task<IReadOnlyList<Project>> ListAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<Project>>([first, second]);
        public Task<ProjectWriteResult> UpdateAsync(Project project, int expectedRevision, CancellationToken ct) => throw new NotSupportedException();
    }

    private static ProjectEditorForm CreateEditor()
    {
        var failures = new OperationFailureHandler(NullLogger<OperationFailureHandler>.Instance);
        return new ProjectEditorForm(new CreateProject(
            new EmptyProjectRepository(),
            TimeProvider.System,
            failures));
    }

    private static void AssertContained(Control parent)
    {
        foreach (var control in parent.Controls.Cast<Control>().Where(control => control.Visible))
        {
            Assert.True(
                parent.ClientRectangle.Contains(control.Bounds),
                $"{control.Name} ({control.GetType().Name}) is clipped at {control.Bounds} in {parent.ClientRectangle}.");
            AssertContained(control);
        }
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }

    private static void RunInSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
        {
            throw new InvalidOperationException("The STA UI assertion failed.", failure);
        }
    }

    private sealed class EmptyProjectRepository : IProjectRepository
    {
        public Task<ProjectWriteResult> AddAsync(Project project, CancellationToken cancellationToken) =>
            Task.FromResult(ProjectWriteResult.Saved);

        public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<Project?>(null);

        public Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Project>>([]);

        public Task<ProjectWriteResult> UpdateAsync(
            Project project,
            int expectedRevision,
            CancellationToken cancellationToken) => Task.FromResult(ProjectWriteResult.Saved);
    }

    private sealed class SingleProjectRepository(Project project) : IProjectRepository
    {
        public Task<ProjectWriteResult> AddAsync(Project value, CancellationToken cancellationToken) =>
            Task.FromResult(ProjectWriteResult.Saved);
        public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<Project?>(id == project.Id ? project : null);
        public Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Project>>([project]);
        public Task<ProjectWriteResult> UpdateAsync(Project value, int expectedRevision,
            CancellationToken cancellationToken) => Task.FromResult(ProjectWriteResult.Saved);
    }

    private sealed class NoOpExportWriter : IProjectExportWriter
    {
        public Task WriteAsync(
            ProjectDto project,
            string targetPath,
            DateTimeOffset exportedAtUtc,
            string applicationVersion,
            CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class EmptyBlockerRepository : IProjectBlockerRepository
    {
        public Task AddAsync(ProjectBlocker blocker, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<ProjectBlocker?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<ProjectBlocker?>(null);
        public Task<IReadOnlyList<ProjectBlocker>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ProjectBlocker>>([]);
        public Task<IReadOnlySet<Guid>> GetProjectIdsWithOpenBlockersAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlySet<Guid>>(new HashSet<Guid>());
        public Task<bool> ResolveAsync(ProjectBlocker blocker, CancellationToken cancellationToken) => Task.FromResult(false);
    }

    private sealed class EmptyRequirementRepository : IRequirementRepository
    {
        public Task<string> GetNextKeyAsync(Guid projectId, CancellationToken cancellationToken) => Task.FromResult("REQ-001");
        public Task<RequirementWriteResult> AddAsync(Requirement requirement, CancellationToken cancellationToken) => Task.FromResult(RequirementWriteResult.Saved);
        public Task<RequirementWriteResult> UpdateAsync(Requirement requirement, int expectedRevision, CancellationToken cancellationToken) => Task.FromResult(RequirementWriteResult.Saved);
        public Task<Requirement?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<Requirement?>(null);
        public Task<IReadOnlyList<Requirement>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Requirement>>([]);
    }

    private sealed class EmptyReferenceRepository : IExternalReferenceRepository
    {
        public Task<RequirementWriteResult> AddAsync(ExternalReference reference, CancellationToken cancellationToken) => Task.FromResult(RequirementWriteResult.Saved);
        public Task<RequirementWriteResult> UpdateAsync(ExternalReference reference, int expectedRevision, CancellationToken cancellationToken) => Task.FromResult(RequirementWriteResult.Saved);
        public Task<ExternalReference?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<ExternalReference?>(null);
        public Task<IReadOnlyList<ExternalReference>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ExternalReference>>([]);
    }

    private sealed class NoOpReferenceOpener : IExternalReferenceOpener
    { public Task OpenAsync(string target, CancellationToken cancellationToken) => Task.CompletedTask; }

    private sealed class EmptySearchReader : ISearchReader
    {
        public Task<SearchPage> SearchAsync(SearchQuery query, CancellationToken cancellationToken = default) =>
            Task.FromResult(new SearchPage([], 0, false));
    }

    private sealed class EmptyTraceabilityReader(Guid projectId) : ITraceabilityReader
    {
        public Task<TraceabilityNode?> GetProjectAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult<TraceabilityNode?>(new(TraceabilityNodeType.Project, projectId, projectId, "UI", []));
    }

    private sealed class NoOpRecoveryService :
        Sasd.Pims.Application.Recovery.IDatabaseBackupService,
        Sasd.Pims.Application.Recovery.IDatabaseRestoreService
    {
        public Task CreateAsync(
            string databasePath,
            string packagePath,
            string applicationVersion,
            CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<string> RestoreAsync(
            string databasePath,
            string packagePath,
            string rollbackDirectory,
            string applicationVersion,
            CancellationToken cancellationToken = default) => Task.FromResult(string.Empty);
    }
}
