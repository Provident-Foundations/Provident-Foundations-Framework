using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Provident.Foundations.Demo.UI;

/// <summary>
/// Provides the framework and business-feature showcase inside the MDI demo application.
/// </summary>
public sealed class ShowcaseDialog : Form
{
    private readonly ShowcaseDataStore _data = ShowcaseDataStore.Instance;
    private readonly TreeView _navigation = new();
    private readonly Panel _pageHost = new();
    private readonly Label _pageTitle = new();
    private readonly Label _pageDescription = new();
    private ListBox? _logList;
    private readonly BindingList<string> _logs = new();
    private ShowcaseTheme _theme = ShowcaseTheme.Provident;
    private string _currentPage = "Dashboard";
    private TextBox? _customerSearch;
    private DataGridView? _customerGrid;
    private DataGridView? _workOrderGrid;
    private DataGridView? _invoiceGrid;
    private DataGridView? _dataExplorerGrid;
    private ComboBox? _dataExplorerEntity;
    private TextBox? _builderEntityName;
    private TextBox? _builderFields;
    private TextBox? _builderRules;
    private ComboBox? _builderTheme;
    private TextBox? _builderPreview;
    private Panel? _themePreview;

    private static readonly (string Name, string Lifetime, string Purpose)[] ServiceCatalog =
    [
        ("MruFileProvider", "Scoped", "Tracks recently opened documents."),
        ("TextFile", "Transient", "Reads and writes text files."),
        ("OperationLog", "Singleton", "Collects sample operation events."),
        ("ShowcaseDataStore", "Singleton", "Provides in-memory demo records."),
        ("ThemePalette", "Scoped", "Applies the selected UI palette.")
    ];

    private static readonly IReadOnlyDictionary<string, ShowcaseTheme> Themes = new Dictionary<string, ShowcaseTheme>
    {
        ["Provident Foundations"] = ShowcaseTheme.Provident,
        ["MWWG"] = ShowcaseTheme.Mwwg,
        ["OCB"] = ShowcaseTheme.Ocb
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="ShowcaseDialog"/> class.
    /// </summary>
    public ShowcaseDialog()
    {
        Text = "Provident Framework Showcase";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(800, 560);
        Size = new Size(1180, 760);
        ShowIcon = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = _theme.Background,
            Padding = new Padding(12)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        _navigation.Dock = DockStyle.Fill;
        _navigation.HideSelection = false;
        _navigation.BorderStyle = BorderStyle.None;
        _navigation.Font = new Font("Segoe UI", 10F);
        _navigation.AfterSelect += HandleNavigationSelected;
        PopulateNavigation();
        layout.Controls.Add(_navigation, 0, 0);

        var pageLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(16, 0, 0, 0)
        };
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(pageLayout, 1, 0);

        var heading = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 8) };
        _pageTitle.Dock = DockStyle.Top;
        _pageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _pageTitle.Height = 36;
        _pageDescription.Dock = DockStyle.Fill;
        _pageDescription.Font = new Font("Segoe UI", 9.5F);
        heading.Controls.Add(_pageDescription);
        heading.Controls.Add(_pageTitle);
        pageLayout.Controls.Add(heading, 0, 0);

        _pageHost.Dock = DockStyle.Fill;
        _pageHost.AutoScroll = true;
        _pageHost.ClientSizeChanged += (_, _) => ResizePageContent();
        pageLayout.Controls.Add(_pageHost, 0, 1);
        _logs.Add("Showcase started. Sample business data is stored in memory.");
        NavigateTo("Dashboard");
    }

    /// <summary>
    /// Selects and displays a showcase page by its navigation name.
    /// </summary>
    /// <param name="pageName">The visible page name.</param>
    public void NavigateTo(string pageName)
    {
        TreeNode? node = FindNode(_navigation.Nodes, pageName);
        if (node is not null)
        {
            _navigation.SelectedNode = node;
        }
        else if (pageName == "Dashboard")
        {
            ShowPage("Dashboard");
        }
    }

    private void PopulateNavigation()
    {
        AddNavigationGroup("Home", "Dashboard");
        AddNavigationGroup("Framework", "Components", "Forms & Validation", "Services", "Logging", "Diagnostics");
        AddNavigationGroup("Theming", "Theme Studio");
        AddNavigationGroup("Business Demo", "Customers", "Work Orders", "Invoices", "Payments", "Reports");
        AddNavigationGroup("Developer Tools", "Data Explorer", "Architecture", "App Builder");
        _navigation.ExpandAll();
    }

    private void AddNavigationGroup(string group, params string[] pages)
    {
        var parent = new TreeNode(group);
        foreach (string page in pages)
        {
            parent.Nodes.Add(new TreeNode(page) { Tag = page });
        }
        _navigation.Nodes.Add(parent);
    }

    private static TreeNode? FindNode(TreeNodeCollection nodes, string pageName)
    {
        foreach (TreeNode node in nodes)
        {
            if (Equals(node.Tag, pageName))
            {
                return node;
            }
            TreeNode? match = FindNode(node.Nodes, pageName);
            if (match is not null)
            {
                return match;
            }
        }
        return null;
    }

    private void HandleNavigationSelected(object? sender, TreeViewEventArgs e)
    {
        if (e.Node is not null && e.Node.Tag is string pageName)
        {
            ShowPage(pageName);
        }
    }

    private void ShowPage(string pageName)
    {
        _currentPage = pageName;
        foreach (Control oldPage in _pageHost.Controls.Cast<Control>().ToArray())
        {
            _pageHost.Controls.Remove(oldPage);
            oldPage.Dispose();
        }
        _customerSearch = null;
        _customerGrid = null;
        _workOrderGrid = null;
        _invoiceGrid = null;
        _dataExplorerGrid = null;
        _dataExplorerEntity = null;
        _builderEntityName = null;
        _builderFields = null;
        _builderRules = null;
        _builderTheme = null;
        _builderPreview = null;
        _themePreview = null;
        _logList = null;

        (string title, string description, Control page) = pageName switch
        {
            "Dashboard" => ("Framework Overview", "A working desktop showcase built on the existing MDI application.", BuildDashboardPage()),
            "Components" => ("Component Showcase", "Common layout, display, input, data, and feedback controls.", BuildComponentsPage()),
            "Theme Studio" => ("Theme Studio", "Switch palettes at runtime or create a custom color theme.", BuildThemePage()),
            "Forms & Validation" => ("Forms and Validation", "Explore validated customer and work-order data entry.", BuildValidationPage()),
            "Customers" => ("Customers", "Create, review, edit, search, and remove customer records.", BuildCustomersPage()),
            "Work Orders" => ("Work Orders", "Schedule service, track status, and maintain job pricing.", BuildWorkOrdersPage()),
            "Invoices" => ("Invoices", "Review invoice totals and outstanding balances.", BuildInvoicesPage()),
            "Payments" => ("Payments", "Record sample payments and review payment history.", BuildPaymentsPage()),
            "Reports" => ("Reports", "Live summaries calculated from the sample business records.", BuildReportsPage()),
            "Services" => ("Services Explorer", "An illustrative service catalog with common lifetimes and purposes.", BuildServicesPage()),
            "Logging" => ("Logging Console", "Generate and inspect sample information, warning, and error events.", BuildLoggingPage()),
            "Diagnostics" => ("Diagnostics", "Runtime, assembly, environment, and sample application status.", BuildDiagnosticsPage()),
            "Data Explorer" => ("Data Explorer", "Inspect and search the in-memory business entities.", BuildDataExplorerPage()),
            "Architecture" => ("Architecture Explorer", "A reference view of the layers and extension points in an application.", BuildArchitecturePage()),
            "App Builder" => ("Rapid Application Builder", "Assemble a sample entity page set from reusable form metadata.", BuildAppBuilderPage()),
            _ => ("Framework Overview", "A working desktop showcase.", BuildDashboardPage())
        };

        _pageTitle.Text = title;
        _pageDescription.Text = description;
        _pageHost.Controls.Add(page);
        ResizePageContent();
        ApplyTheme(this);
    }

    private void ResizePageContent()
    {
        int width = System.Math.Max(360, _pageHost.ClientSize.Width - 35);
        foreach (Control page in _pageHost.Controls)
        {
            page.Width = width;
            if (page is FlowLayoutPanel flow)
            {
                foreach (Control item in flow.Controls)
                {
                    if (item is GroupBox or TableLayoutPanel)
                    {
                        item.Width = width;
                    }
                }
            }
        }
    }

    private Control CreatePageFlow()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 0, 10, 12),
            Width = System.Math.Max(360, _pageHost.ClientSize.Width - 25)
        };
    }

    private int PageWidth => System.Math.Max(360, _pageHost.ClientSize.Width - 45);

    private GroupBox Section(string title, Control content, int? height = null)
    {
        var section = new GroupBox
        {
            Text = title,
            Width = PageWidth,
            AutoSize = height is null,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 14)
        };
        if (height is int fixedHeight)
        {
            section.Height = fixedHeight;
        }
        content.Dock = DockStyle.Fill;
        section.Controls.Add(content);
        return section;
    }

    private static Label TextLabel(string text, int height = 28)
    {
        return new Label { Text = text, AutoSize = true, MaximumSize = new Size(1000, 0), Margin = new Padding(4), Height = height };
    }

    private static Button ActionButton(string text, EventHandler handler)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(100, 34), Margin = new Padding(4), Padding = new Padding(5, 2, 5, 2) };
        button.Click += handler;
        return button;
    }

    private FlowLayoutPanel ButtonRow(params Control[] controls)
    {
        var row = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(0, 4, 0, 4) };
        row.Controls.AddRange(controls);
        return row;
    }

    private Control BuildDashboardPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var assembly = Assembly.GetExecutingAssembly();
        string appVersion = assembly.GetName().Version?.ToString() ?? "Unknown";
        string frameworkVersion = typeof(Provident.Foundations.IO.Mru.MruFileProvider).Assembly.GetName().Version?.ToString() ?? "Unknown";
        var metrics = new TableLayoutPanel { ColumnCount = 4, RowCount = 2, Dock = DockStyle.Top, Height = 146, Width = PageWidth, Padding = new Padding(0, 4, 0, 10) };
        for (int i = 0; i < 4; i++)
        {
            metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }
        metrics.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        metrics.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        AddMetric(metrics, "Framework version", frameworkVersion, 0, 0);
        AddMetric(metrics, "Application", "Framework Showcase", 1, 0);
        AddMetric(metrics, "Runtime", Environment.Version.ToString(), 2, 0);
        AddMetric(metrics, "App version", appVersion, 3, 0);
        AddMetric(metrics, "Environment", "Desktop sample", 0, 1);
        AddMetric(metrics, "Customers", _data.Customers.Count.ToString(), 1, 1);
        AddMetric(metrics, "Open work", _data.WorkOrders.Count(work => work.Status != "Completed").ToString(), 2, 1);
        AddMetric(metrics, "Theme", _theme.Name, 3, 1);
        flow.Controls.Add(metrics);

        var overview = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill, Padding = new Padding(4) };
        overview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        overview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        var appStatus = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        appStatus.Controls.Add(TextLabel("Current theme: " + _theme.Name));
        appStatus.Controls.Add(TextLabel("Signed-in user: Demo User (local sample)"));
        appStatus.Controls.Add(TextLabel("Navigation: Framework, Theming, Business Demo, Developer Tools"));
        appStatus.Controls.Add(TextLabel("Feature flags: Sample data enabled; external services disabled"));
        appStatus.Controls.Add(TextLabel("Cache: In-memory business records; no external cache"));
        appStatus.Controls.Add(TextLabel("Registered services shown here are illustrative, not a DI container."));
        overview.Controls.Add(appStatus, 0, 0);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, AutoScroll = true };
        actions.Controls.Add(ActionButton("Refresh data", (_, _) => { UpdateCurrentPage(); AddLog("Dashboard data refreshed."); }));
        actions.Controls.Add(ActionButton("Change theme", (_, _) => NavigateTo("Theme Studio")));
        actions.Controls.Add(ActionButton("Sample notification", (_, _) => MessageBox.Show(this, "Sample notification generated.", "Showcase", MessageBoxButtons.OK, MessageBoxIcon.Information)));
        actions.Controls.Add(ActionButton("Write log", (_, _) => { AddLog("Information: quick action executed."); MessageBox.Show(this, "An information event was added to the logging console.", "Showcase"); }));
        overview.Controls.Add(actions, 1, 0);
        flow.Controls.Add(Section("Application status and quick actions", overview, 190));
        flow.Controls.Add(Section("Registered service examples", CreateServiceGrid(), 230));
        flow.Controls.Add(Section("About this sample", TextLabel("This is an additive Windows Forms showcase. Business records, logs, and theme choices live only for the current process; no network or persistent database is configured."), 90));
        return flow;
    }

    private static void AddMetric(TableLayoutPanel layout, string title, string value, int column, int row)
    {
        var tile = new Panel { Dock = DockStyle.Fill, Margin = new Padding(4), Padding = new Padding(8) };
        var titleLabel = new Label { Text = title, Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 8.5F) };
        var valueLabel = new Label { Text = value, Dock = DockStyle.Fill, AutoEllipsis = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        tile.Controls.Add(valueLabel);
        tile.Controls.Add(titleLabel);
        layout.Controls.Add(tile, column, row);
    }

    private Control BuildComponentsPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var cards = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true };
        cards.Controls.Add(CreateSampleCard("Metric card", "24", "Jobs completed this month"));
        cards.Controls.Add(CreateSampleCard("Feature card", "Reusable", "Compose views from focused controls."));
        cards.Controls.Add(CreateSampleCard("Status card", "Ready", "All local sample modules are available."));
        cards.Controls.Add(CreateSampleCard("Information tile", "MVP", "Customer and work-order workflows."));
        flow.Controls.Add(Section("Display components", cards, 190));

        var inputs = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true };
        inputs.Controls.Add(new TextBox { PlaceholderText = "Text input", Width = 190, Margin = new Padding(8) });
        inputs.Controls.Add(new TextBox { PlaceholderText = "Currency", Width = 110, Margin = new Padding(8) });
        inputs.Controls.Add(new DateTimePicker { Width = 150, Margin = new Padding(8) });
        var dropdown = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(8) };
        dropdown.Items.AddRange(["Scheduled", "In progress", "Completed"]);
        dropdown.SelectedIndex = 0;
        inputs.Controls.Add(dropdown);
        inputs.Controls.Add(new CheckBox { Text = "Include inactive", AutoSize = true, Margin = new Padding(8) });
        inputs.Controls.Add(new CheckBox { Text = "Enabled", Appearance = Appearance.Button, AutoSize = true, Margin = new Padding(8) });
        flow.Controls.Add(Section("Input controls", inputs, 110));

        var feedback = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true };
        feedback.Controls.Add(new Label { Text = "Success: Changes saved.", AutoSize = true, Padding = new Padding(8), Margin = new Padding(6) });
        feedback.Controls.Add(new Label { Text = "Warning: Review outstanding balances.", AutoSize = true, Padding = new Padding(8), Margin = new Padding(6) });
        feedback.Controls.Add(new ProgressBar { Value = 68, Width = 190, Height = 24, Margin = new Padding(8) });
        feedback.Controls.Add(ActionButton("Show dialog", (_, _) => MessageBox.Show(this, "This is a standard confirmation-style dialog.", "Dialog component", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)));
        flow.Controls.Add(Section("Feedback and dialogs", feedback, 100));
        flow.Controls.Add(Section("Data components", CreateGrid(_data.Customers), 270));
        return flow;
    }

    private static Control CreateSampleCard(string title, string value, string description)
    {
        var card = new Panel { Width = 205, Height = 112, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(10), Margin = new Padding(6) };
        card.Controls.Add(new Label { Text = description, Dock = DockStyle.Bottom, Height = 36, AutoEllipsis = true });
        card.Controls.Add(new Label { Text = value, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16F, FontStyle.Bold) });
        card.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
        return card;
    }

    private Control BuildThemePage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var choices = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true };
        foreach (string themeName in Themes.Keys)
        {
            choices.Controls.Add(ActionButton(themeName, (_, _) => SetTheme(Themes[themeName])));
        }
        choices.Controls.Add(ActionButton("Custom primary…", (_, _) => ChooseCustomColor("Primary")));
        choices.Controls.Add(ActionButton("Custom secondary…", (_, _) => ChooseCustomColor("Secondary")));
        choices.Controls.Add(ActionButton("Custom accent…", (_, _) => ChooseCustomColor("Accent")));
        flow.Controls.Add(Section("Available themes", choices, 90));

        _themePreview = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        _themePreview.Controls.Add(TextLabel($"Active palette: {_theme.Name}\nPrimary, secondary, accent, surface, and background colors are applied to this window."));
        flow.Controls.Add(Section("Live preview", _themePreview, 110));
        var notes = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        notes.Controls.Add(TextLabel("Provident Foundations: deep navy, bright blue, white, and silver."));
        notes.Controls.Add(TextLabel("MWWG: blue, gold, and green."));
        notes.Controls.Add(TextLabel("OCB: ocean blue, light gray, and white."));
        notes.Controls.Add(TextLabel("Custom typography and border/shadow design tokens are represented by the shared theme palette; this desktop MVP exposes color selection."));
        flow.Controls.Add(Section("Theme tokens", notes, 150));
        return flow;
    }

    private void ChooseCustomColor(string colorToken)
    {
        Color currentColor = colorToken switch
        {
            "Secondary" => _theme.Secondary,
            "Accent" => _theme.Accent,
            _ => _theme.Primary
        };
        using var dialog = new ColorDialog { Color = currentColor, FullOpen = true };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            ShowcaseTheme customTheme = colorToken switch
            {
                "Secondary" => _theme with { Name = "Custom", Secondary = dialog.Color },
                "Accent" => _theme with { Name = "Custom", Accent = dialog.Color },
                _ => _theme with { Name = "Custom", Primary = dialog.Color }
            };
            SetTheme(customTheme);
        }
    }

    private void SetTheme(ShowcaseTheme theme)
    {
        _theme = theme;
        ApplyTheme(this);
        if (_currentPage == "Dashboard")
        {
            ShowPage("Dashboard");
        }
        else if (_currentPage == "Theme Studio")
        {
            ShowPage("Theme Studio");
        }
        AddLog($"Theme changed to {theme.Name}.");
    }

    private void ApplyTheme(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            control.ForeColor = _theme.Foreground;
            control.BackColor = control switch
            {
                GroupBox or Panel or TableLayoutPanel or FlowLayoutPanel => _theme.Surface,
                TextBox or ComboBox or DateTimePicker or ListBox or TreeView => Color.White,
                Button => _theme.Primary,
                DataGridView => Color.White,
                _ => _theme.Background
            };
            if (control is Button button)
            {
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = _theme.Secondary;
            }
            if (control is DataGridView grid)
            {
                grid.BackgroundColor = Color.White;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = _theme.Primary;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.DefaultCellStyle.ForeColor = Color.FromArgb(35, 40, 48);
                grid.DefaultCellStyle.SelectionBackColor = _theme.Accent;
                grid.DefaultCellStyle.SelectionForeColor = Color.White;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            }
            ApplyTheme(control);
        }
    }

    private Control BuildValidationPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var description = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        description.Controls.Add(TextLabel("Customer rules: first and last name are required; email must be valid; duplicate email addresses are rejected; phone numbers are checked when provided."));
        description.Controls.Add(TextLabel("Work-order rules: customer and service type are required; service date must be valid; price must be greater than zero; status must be supported."));
        description.Controls.Add(TextLabel("This desktop sample validates locally. Server/API errors and persistence conflicts are not simulated as real services."));
        flow.Controls.Add(Section("Validation examples", description, 135));
        flow.Controls.Add(ButtonRow(
            ActionButton("Try customer form", (_, _) => EditCustomer(null)),
            ActionButton("Try work-order form", (_, _) => EditWorkOrder(null))));
        return flow;
    }

    private Control BuildCustomersPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var actions = ButtonRow(
            ActionButton("Add customer", (_, _) => EditCustomer(null)),
            ActionButton("Edit selected", (_, _) => EditSelectedCustomer()),
            ActionButton("Delete selected", (_, _) => DeleteSelectedCustomer()));
        var searchRow = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(4) };
        searchRow.Controls.Add(new Label { Text = "Search", AutoSize = true, Padding = new Padding(0, 8, 4, 0) });
        _customerSearch = new TextBox { Width = 300, PlaceholderText = "Name, company, or email" };
        _customerSearch.TextChanged += (_, _) => RefreshCustomerGrid();
        searchRow.Controls.Add(_customerSearch);
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(4) };
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(actions, 0, 0);
        _customerGrid = CreateGrid(_data.Customers);
        body.Controls.Add(_customerGrid, 0, 1);
        flow.Controls.Add(searchRow);
        flow.Controls.Add(Section("Customer directory", body, 390));
        return flow;
    }

    private void RefreshCustomerGrid()
    {
        if (_customerGrid is null)
        {
            return;
        }
        string term = _customerSearch?.Text.Trim() ?? "";
        _customerGrid.DataSource = string.IsNullOrEmpty(term)
            ? _data.Customers
            : _data.Customers.Where(customer => customer.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || customer.Company.Contains(term, StringComparison.OrdinalIgnoreCase)
                || customer.Email.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private ShowcaseCustomer? SelectedCustomer() => _customerGrid?.CurrentRow?.DataBoundItem as ShowcaseCustomer;

    private void EditSelectedCustomer()
    {
        ShowcaseCustomer? customer = SelectedCustomer();
        if (customer is null)
        {
            MessageBox.Show(this, "Select a customer to edit.", "Customers", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        EditCustomer(customer);
    }

    private void EditCustomer(ShowcaseCustomer? existing)
    {
        var (form, fields) = CreateEditor(existing is null ? "New customer" : "Edit customer",
            ("First name", false), ("Last name", false), ("Company", false), ("Email", false), ("Phone", false), ("Notes", true));
        if (existing is not null)
        {
            string[] values = [existing.FirstName, existing.LastName, existing.Company, existing.Email, existing.Phone, existing.Notes];
            for (int i = 0; i < fields.Length; i++) fields[i].Text = values[i];
        }
        while (form.ShowDialog(this) == DialogResult.OK)
        {
            string email = fields[3].Text.Trim();
            bool duplicate = _data.Customers.Any(customer => customer != existing && string.Equals(customer.Email, email, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(fields[0].Text) || string.IsNullOrWhiteSpace(fields[1].Text))
            {
                MessageBox.Show(this, "First name and last name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
            {
                MessageBox.Show(this, "Enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (duplicate)
            {
                MessageBox.Show(this, "A customer with this email address already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (!string.IsNullOrWhiteSpace(fields[4].Text) && !System.Text.RegularExpressions.Regex.IsMatch(fields[4].Text.Trim(), @"^\+?[0-9\s().-]{7,20}$"))
            {
                MessageBox.Show(this, "Enter a valid phone number or leave the field blank.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var customer = existing ?? new ShowcaseCustomer();
                customer.FirstName = fields[0].Text.Trim();
                customer.LastName = fields[1].Text.Trim();
                customer.Company = fields[2].Text.Trim();
                customer.Email = email;
                customer.Phone = fields[4].Text.Trim();
                customer.Notes = fields[5].Text.Trim();
                if (existing is null) _data.Customers.Add(customer);
                _data.Customers.ResetBindings();
                RefreshCustomerGrid();
                UpdateCurrentPage();
                AddLog($"Customer {customer.FullName} saved.");
                break;
            }
            form.DialogResult = DialogResult.None;
        }
        form.Dispose();
    }

    private void DeleteSelectedCustomer()
    {
        ShowcaseCustomer? customer = SelectedCustomer();
        if (customer is null) return;
        if (_data.WorkOrders.Any(workOrder => workOrder.Customer.Equals(customer.FullName, StringComparison.OrdinalIgnoreCase))
            || _data.Invoices.Any(invoice => invoice.Customer.Equals(customer.FullName, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(this, "This customer has work orders or invoices. Remove or reassign those records before deleting the customer.", "Customer in use", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(this, $"Delete {customer.FullName}?", "Delete customer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            _data.Customers.Remove(customer);
            RefreshCustomerGrid();
            UpdateCurrentPage();
            AddLog($"Customer {customer.FullName} deleted.");
        }
    }

    private Control BuildWorkOrdersPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        flow.Controls.Add(ButtonRow(
            ActionButton("Add work order", (_, _) => EditWorkOrder(null)),
            ActionButton("Edit / assign selected", (_, _) => EditSelectedWorkOrder()),
            ActionButton("Complete selected", (_, _) => CompleteSelectedWorkOrder()),
            ActionButton("Delete selected", (_, _) => DeleteSelectedWorkOrder())));
        _workOrderGrid = CreateGrid(_data.WorkOrders);
        flow.Controls.Add(Section("Work order schedule", _workOrderGrid, 390));
        return flow;
    }

    private void EditSelectedWorkOrder()
    {
        ShowcaseWorkOrder? workOrder = _workOrderGrid?.CurrentRow?.DataBoundItem as ShowcaseWorkOrder;
        if (workOrder is null)
        {
            MessageBox.Show(this, "Select a work order to edit or assign.", "Work orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        EditWorkOrder(workOrder);
    }

    private void EditWorkOrder(ShowcaseWorkOrder? existing)
    {
        var (form, fields) = CreateEditor(existing is null ? "New work order" : "Edit work order",
            ("Customer name", false), ("Service date", false), ("Service type", false), ("Price", false), ("Assigned to", false), ("Status (Scheduled / In progress / Completed)", false));
        if (existing is not null)
        {
            fields[0].Text = existing.Customer;
            fields[1].Text = existing.ServiceDate.ToString("yyyy-MM-dd");
            fields[2].Text = existing.ServiceType;
            fields[3].Text = existing.Price.ToString("0.00");
            fields[4].Text = existing.AssignedTo;
            fields[5].Text = existing.Status;
        }
        else
        {
            fields[1].Text = DateTime.Today.ToString("yyyy-MM-dd");
            fields[5].Text = "Scheduled";
        }
        while (form.ShowDialog(this) == DialogResult.OK)
        {
            string customerName = fields[0].Text.Trim();
            string status = fields[5].Text.Trim();
            bool validDate = DateTime.TryParse(fields[1].Text, out DateTime serviceDate);
            bool validPrice = decimal.TryParse(fields[3].Text, out decimal price) && price > 0;
            bool customerExists = _data.Customers.Any(customer => customer.FullName.Equals(customerName, StringComparison.OrdinalIgnoreCase));
            bool validStatus = new[] { "Scheduled", "In progress", "Completed" }.Contains(status, StringComparer.OrdinalIgnoreCase);
            if (!customerExists || string.IsNullOrWhiteSpace(fields[2].Text) || !validDate || !validPrice || !validStatus)
            {
                MessageBox.Show(this, "Choose an existing customer, enter a valid date and service type, use a price greater than zero, and select a supported status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var workOrder = existing ?? new ShowcaseWorkOrder();
                workOrder.Customer = customerName;
                workOrder.ServiceDate = serviceDate;
                workOrder.ServiceType = fields[2].Text.Trim();
                workOrder.Price = price;
                workOrder.AssignedTo = fields[4].Text.Trim();
                workOrder.Status = new[] { "Scheduled", "In progress", "Completed" }.First(item => item.Equals(status, StringComparison.OrdinalIgnoreCase));
                if (existing is null) _data.WorkOrders.Add(workOrder);
                _workOrderGrid?.Refresh();
                UpdateCurrentPage();
                AddLog($"Work order for {workOrder.Customer} saved.");
                break;
            }
            form.DialogResult = DialogResult.None;
        }
        form.Dispose();
    }

    private void CompleteSelectedWorkOrder()
    {
        ShowcaseWorkOrder? workOrder = _workOrderGrid?.CurrentRow?.DataBoundItem as ShowcaseWorkOrder;
        if (workOrder is null) return;
        workOrder.Status = "Completed";
        _workOrderGrid?.Refresh();
        UpdateCurrentPage();
        AddLog($"Work order for {workOrder.Customer} marked completed.");
    }

    private void DeleteSelectedWorkOrder()
    {
        ShowcaseWorkOrder? workOrder = _workOrderGrid?.CurrentRow?.DataBoundItem as ShowcaseWorkOrder;
        if (workOrder is null) return;
        if (MessageBox.Show(this, "Delete the selected work order?", "Delete work order", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            _data.WorkOrders.Remove(workOrder);
            _workOrderGrid?.Refresh();
            UpdateCurrentPage();
            AddLog($"Work order for {workOrder.Customer} deleted.");
        }
    }

    private Control BuildInvoicesPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        flow.Controls.Add(ButtonRow(
            ActionButton("Create invoice", (_, _) => EditInvoice(null)),
            ActionButton("Edit selected", (_, _) => EditSelectedInvoice())));
        _invoiceGrid = CreateGrid(_data.Invoices);
        flow.Controls.Add(Section("Invoice register", _invoiceGrid, 330));
        flow.Controls.Add(TextLabel("Balance is calculated from invoice total minus payments recorded in this in-memory sample."));
        return flow;
    }

    private void EditSelectedInvoice()
    {
        ShowcaseInvoice? invoice = _invoiceGrid?.CurrentRow?.DataBoundItem as ShowcaseInvoice;
        if (invoice is null)
        {
            MessageBox.Show(this, "Select an invoice to edit.", "Invoices", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        EditInvoice(invoice);
    }

    private void EditInvoice(ShowcaseInvoice? existing)
    {
        if (_data.Customers.Count == 0)
        {
            MessageBox.Show(this, "Create a customer before creating an invoice.", "Invoices", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var (form, fields) = CreateEditor(existing is null ? "Create invoice" : "Edit invoice",
            ("Customer name", false), ("Invoice number", false), ("Total", false));
        fields[0].Text = existing?.Customer ?? _data.Customers[0].FullName;
        fields[1].Text = existing?.InvoiceNumber ?? $"INV-{1001 + _data.Invoices.Count}";
        fields[2].Text = existing?.Total.ToString("0.00") ?? "0.00";
        while (form.ShowDialog(this) == DialogResult.OK)
        {
            string customer = fields[0].Text.Trim();
            string invoiceNumber = fields[1].Text.Trim();
            bool customerExists = _data.Customers.Any(item => item.FullName.Equals(customer, StringComparison.OrdinalIgnoreCase));
            bool numberInUse = _data.Invoices.Any(item => item != existing && item.InvoiceNumber.Equals(invoiceNumber, StringComparison.OrdinalIgnoreCase));
            bool validTotal = decimal.TryParse(fields[2].Text, out decimal total) && total > 0 && (existing is null || total >= existing.Paid);
            if (!customerExists || string.IsNullOrWhiteSpace(invoiceNumber) || numberInUse || !validTotal)
            {
                MessageBox.Show(this, "Choose an existing customer, use a unique invoice number, and enter a total greater than zero that is not below payments already received.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                form.DialogResult = DialogResult.None;
                continue;
            }
            var invoice = existing ?? new ShowcaseInvoice { Date = DateTime.Today };
            if (existing is not null)
            {
                foreach (var payment in _data.Payments.Where(item => item.Reference.Equals(invoice.InvoiceNumber, StringComparison.OrdinalIgnoreCase)))
                {
                    payment.Reference = invoiceNumber;
                    payment.Customer = customer;
                }
            }
            invoice.Customer = customer;
            invoice.InvoiceNumber = invoiceNumber;
            invoice.Total = total;
            if (existing is null) _data.Invoices.Add(invoice);
            AddLog($"Invoice {invoice.InvoiceNumber} saved.");
            UpdateCurrentPage();
            break;
        }
        form.Dispose();
    }

    private Control BuildPaymentsPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        flow.Controls.Add(ButtonRow(ActionButton("Record payment", (_, _) => RecordPayment())));
        flow.Controls.Add(Section("Payment history", CreateGrid(_data.Payments), 330));
        return flow;
    }

    private void RecordPayment()
    {
        if (_data.Invoices.Count == 0)
        {
            MessageBox.Show(this, "Create an invoice before recording a payment.", "Payments", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var (form, fields) = CreateEditor("Record payment", ("Invoice number", false), ("Amount", false), ("Method", false));
        fields[0].Text = _data.Invoices[0].InvoiceNumber;
        fields[2].Text = "Card";
        while (form.ShowDialog(this) == DialogResult.OK)
        {
            ShowcaseInvoice? invoice = _data.Invoices.FirstOrDefault(item => item.InvoiceNumber.Equals(fields[0].Text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (invoice is null || !decimal.TryParse(fields[1].Text, out decimal amount) || amount <= 0 || amount > invoice.Balance || string.IsNullOrWhiteSpace(fields[2].Text))
            {
                MessageBox.Show(this, "Select an invoice with a positive outstanding balance and enter a valid payment amount and method.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                invoice.Paid += amount;
                _data.Payments.Add(new ShowcasePayment { Date = DateTime.Today, Customer = invoice.Customer, Reference = invoice.InvoiceNumber, Amount = amount, Method = fields[2].Text.Trim() });
                AddLog($"Payment of {amount:C} recorded for {invoice.InvoiceNumber}.");
                ShowPage(_currentPage);
                break;
            }
            form.DialogResult = DialogResult.None;
        }
        form.Dispose();
    }

    private Control BuildReportsPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        decimal revenue = _data.Payments.Sum(payment => payment.Amount);
        decimal outstanding = _data.Invoices.Sum(invoice => invoice.Balance);
        var cards = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
        cards.Controls.Add(CreateSampleCard("Recorded revenue", revenue.ToString("C"), "Payments received"));
        cards.Controls.Add(CreateSampleCard("Outstanding", outstanding.ToString("C"), "Invoice balances"));
        cards.Controls.Add(CreateSampleCard("Upcoming work", _data.WorkOrders.Count(order => order.ServiceDate >= DateTime.Today && order.Status != "Completed").ToString(), "Scheduled or active"));
        cards.Controls.Add(CreateSampleCard("Customers", _data.Customers.Count.ToString(), "Current customer list"));
        flow.Controls.Add(Section("Business summary", cards, 170));
        flow.Controls.Add(Section("Upcoming work", CreateGrid(_data.WorkOrders.Where(order => order.ServiceDate >= DateTime.Today).ToList()), 300));
        return flow;
    }

    private Control BuildServicesPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        flow.Controls.Add(TextLabel("This catalog is illustrative: it documents example responsibilities and lifetimes, not services resolved by a configured DI container."));
        flow.Controls.Add(Section("Service catalog", CreateServiceGrid(), 270));
        var config = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        config.Controls.Add(TextLabel("Application: Provident Framework Showcase"));
        config.Controls.Add(TextLabel("Runtime: " + Environment.Version));
        config.Controls.Add(TextLabel("Persistence: in-memory sample data"));
        config.Controls.Add(TextLabel("External API: not configured"));
        flow.Controls.Add(Section("Active sample configuration", config, 130));
        var actions = ButtonRow(
            ActionButton("View cache", (_, _) => MessageBox.Show(this, $"In-memory entities: {_data.Customers.Count} customers, {_data.WorkOrders.Count} work orders.", "Sample cache")),
            ActionButton("Clear log", (_, _) => { _logs.Clear(); AddLog("Sample log cleared."); }),
            ActionButton("Refresh sample", (_, _) => { ShowPage(_currentPage); AddLog("Service showcase refreshed."); }));
        flow.Controls.Add(actions);
        return flow;
    }

    private Control BuildLoggingPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var actions = ButtonRow(
            ActionButton("Information", (_, _) => AddLog("Information: sample operation completed.")),
            ActionButton("Warning", (_, _) => AddLog("Warning: sample operation needs attention.")),
            ActionButton("Error", (_, _) => AddLog("Error: simulated operation failure.")),
            ActionButton("Simulate exception", (_, _) => AddLog("Exception: InvalidOperationException (simulated; not thrown).")));
        flow.Controls.Add(actions);
        _logList = new ListBox { DataSource = _logs, Dock = DockStyle.Fill };
        flow.Controls.Add(Section("Recent events", _logList, 360));
        return flow;
    }

    private Control BuildDiagnosticsPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var details = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        Assembly assembly = Assembly.GetExecutingAssembly();
        details.Controls.Add(TextLabel("Application: " + Application.ProductName));
        details.Controls.Add(TextLabel("Assembly: " + assembly.GetName().Name));
        details.Controls.Add(TextLabel("Version: " + (assembly.GetName().Version?.ToString() ?? "Unknown")));
        details.Controls.Add(TextLabel("Framework runtime: " + RuntimeInformation.FrameworkDescription));
        details.Controls.Add(TextLabel("Operating system: " + RuntimeInformation.OSDescription));
        details.Controls.Add(TextLabel("Process architecture: " + RuntimeInformation.ProcessArchitecture));
        details.Controls.Add(TextLabel("Environment: Desktop sample (no hosting environment configured)"));
        details.Controls.Add(TextLabel("Loaded Provident assemblies: " + AppDomain.CurrentDomain.GetAssemblies().Count(item => item.GetName().Name?.StartsWith("Provident", StringComparison.Ordinal) == true)));
        details.Controls.Add(TextLabel("Business records: " + (_data.Customers.Count + _data.WorkOrders.Count + _data.Invoices.Count + _data.Payments.Count)));
        flow.Controls.Add(Section("Runtime diagnostics", details, 280));
        flow.Controls.Add(Section("Registered service examples", CreateServiceGrid(), 230));
        flow.Controls.Add(ActionButton("Refresh diagnostics", (_, _) => ShowPage("Diagnostics")));
        return flow;
    }

    private Control BuildDataExplorerPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var selector = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(4) };
        selector.Controls.Add(new Label { Text = "Entity", AutoSize = true, Padding = new Padding(0, 7, 4, 0) });
        _dataExplorerEntity = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
        _dataExplorerEntity.Items.AddRange(["Customers", "Work Orders", "Invoices", "Payments"]);
        _dataExplorerEntity.SelectedIndexChanged += (_, _) => RefreshDataExplorer();
        _dataExplorerEntity.SelectedIndex = 0;
        selector.Controls.Add(_dataExplorerEntity);
        flow.Controls.Add(selector);
        _dataExplorerGrid = CreateGrid(_data.Customers);
        flow.Controls.Add(Section("Entity records", _dataExplorerGrid, 390));
        flow.Controls.Add(TextLabel("The example uses a small in-memory store; no database or production repository is configured."));
        return flow;
    }

    private void RefreshDataExplorer()
    {
        if (_dataExplorerGrid is null || _dataExplorerEntity?.SelectedItem is not string selected) return;
        _dataExplorerGrid.DataSource = selected switch
        {
            "Work Orders" => _data.WorkOrders,
            "Invoices" => _data.Invoices,
            "Payments" => _data.Payments,
            _ => _data.Customers
        };
    }

    private Control BuildArchitecturePage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var architecture = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        string[] layers = ["Presentation: WinForms MDI views and reusable controls", "Feature modules: customers, work orders, invoices, and reports", "Application services: business workflows and validation", "Domain models: customer, work order, invoice, and payment records", "Data access: in-memory sample store (replace with repository implementation)", "Infrastructure: framework utilities, logging, and platform-specific services"];
        for (int index = 0; index < layers.Length; index++)
        {
            architecture.Controls.Add(TextLabel((index == layers.Length - 1 ? "" : "↓  ") + layers[index]));
        }
        flow.Controls.Add(Section("Application layers", architecture, 245));
        var guidance = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        guidance.Controls.Add(TextLabel("Create a feature: define its model and workflow, add a focused view, then link it through navigation."));
        guidance.Controls.Add(TextLabel("Create a service: isolate behavior behind a contract and register it in the application's composition root."));
        guidance.Controls.Add(TextLabel("Extend the UI: compose existing controls and apply shared theme tokens."));
        guidance.Controls.Add(TextLabel("Production applications should use persistent repositories, authentication, and server-side validation as appropriate."));
        flow.Controls.Add(Section("Developer guidance", guidance, 175));
        return flow;
    }

    private Control BuildAppBuilderPage()
    {
        var flow = (FlowLayoutPanel)CreatePageFlow();
        var inputs = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        _builderEntityName = new TextBox { Width = 320, PlaceholderText = "e.g. ServiceVisit" };
        _builderFields = new TextBox { Width = 480, PlaceholderText = "Name, Email, ServiceDate", Text = "Name, Email, ServiceDate" };
        _builderRules = new TextBox { Width = 480, PlaceholderText = "Name: required; Email: valid email", Text = "Name: required; Email: valid email" };
        _builderTheme = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        _builderTheme.Items.AddRange(Themes.Keys.Cast<object>().Append("Custom").ToArray());
        _builderTheme.SelectedItem = Themes.ContainsKey(_theme.Name) ? _theme.Name : "Custom";
        inputs.Controls.Add(TextLabel("Entity name"));
        inputs.Controls.Add(_builderEntityName);
        inputs.Controls.Add(TextLabel("Comma-separated fields"));
        inputs.Controls.Add(_builderFields);
        inputs.Controls.Add(TextLabel("Validation rules"));
        inputs.Controls.Add(_builderRules);
        inputs.Controls.Add(TextLabel("Theme"));
        inputs.Controls.Add(_builderTheme);
        inputs.Controls.Add(ActionButton("Build preview", (_, _) => BuildEntityPreview()));
        flow.Controls.Add(Section("Entity definition", inputs, 170));
        _builderPreview = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 9F) };
        flow.Controls.Add(Section("Generated page-set preview", _builderPreview, 300));
        flow.Controls.Add(TextLabel("This tool previews a reusable CRUD page set; it does not write source files or generate a production application."));
        return flow;
    }

    private void BuildEntityPreview()
    {
        string entity = _builderEntityName?.Text.Trim() ?? "";
        string[] fields = (_builderFields?.Text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (string.IsNullOrWhiteSpace(entity) || !entity.All(character => char.IsLetterOrDigit(character) || character == '_') || fields.Length == 0)
        {
            MessageBox.Show(this, "Enter a valid entity name and at least one field.", "App Builder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string rules = string.IsNullOrWhiteSpace(_builderRules?.Text) ? "No validation rules specified" : _builderRules.Text.Trim();
        string theme = _builderTheme?.SelectedItem?.ToString() ?? _theme.Name;
        _builderPreview!.Text = $"Entity: {entity}\r\nFields: {string.Join(", ", fields)}\r\nValidation rules: {rules}\r\n\r\nPages assembled from reusable patterns:\r\n- {entity} list (search, sort, paging)\r\n- {entity} details\r\n- Create {entity}\r\n- Edit {entity}\r\n- Delete confirmation\r\n\r\nTheme: {theme}\r\nData source: in-memory sample repository";
        AddLog($"Page-set preview generated for {entity}.");
    }

    private DataGridView CreateServiceGrid()
    {
        var rows = ServiceCatalog.Select(item => new { Service = item.Name, Lifetime = item.Lifetime, Purpose = item.Purpose }).ToList();
        return CreateGrid(rows);
    }

    private static DataGridView CreateGrid(object dataSource)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            DataSource = dataSource
        };
        return grid;
    }

    private (Form Form, TextBox[] Fields) CreateEditor(string title, params (string Label, bool Multiline)[] definitions)
    {
        var form = new Form
        {
            Text = title,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(480, 115 + definitions.Sum(item => item.Multiline ? 88 : 62))
        };
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(12) };
        form.Controls.Add(panel);
        var fields = new TextBox[definitions.Length];
        for (int i = 0; i < definitions.Length; i++)
        {
            var fieldPanel = new Panel { Width = 430, Height = definitions[i].Multiline ? 82 : 56, Margin = new Padding(2) };
            var label = new Label { Text = definitions[i].Label, Dock = DockStyle.Top, Height = 21 };
            var textBox = new TextBox { Dock = DockStyle.Bottom, Width = 420, Multiline = definitions[i].Multiline, Height = definitions[i].Multiline ? 56 : 28 };
            fieldPanel.Controls.Add(textBox);
            fieldPanel.Controls.Add(label);
            panel.Controls.Add(fieldPanel);
            fields[i] = textBox;
        }
        var buttons = new FlowLayoutPanel { Width = 420, Height = 42, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Margin = new Padding(2, 8, 2, 2) };
        var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.Add(ok);
        buttons.Controls.Add(cancel);
        panel.Controls.Add(buttons);
        form.AcceptButton = ok;
        form.CancelButton = cancel;
        return (form, fields);
    }

    private void AddLog(string message)
    {
        _logs.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");
        while (_logs.Count > 200)
        {
            _logs.RemoveAt(_logs.Count - 1);
        }
        if (_currentPage == "Logging")
        {
            _logList?.Refresh();
        }
    }

    private void UpdateCurrentPage()
    {
        if (_currentPage is "Dashboard" or "Reports" or "Invoices" or "Payments" or "Data Explorer")
        {
            string page = _currentPage;
            ShowPage(page);
        }
    }

    private void ApplyTheme(ShowcaseDialog form)
    {
        form.BackColor = _theme.Background;
        form.ForeColor = _theme.Foreground;
        ApplyTheme((Control)form);
        _navigation.BackColor = _theme.Surface;
        _navigation.ForeColor = _theme.Foreground;
        _pageTitle.ForeColor = _theme.Primary;
        _pageDescription.ForeColor = _theme.Foreground;
    }

    private sealed record ShowcaseTheme(string Name, Color Primary, Color Secondary, Color Accent, Color Background, Color Surface, Color Foreground)
    {
        public static ShowcaseTheme Provident { get; } = new("Provident Foundations", Color.FromArgb(20, 45, 80), Color.FromArgb(48, 116, 190), Color.FromArgb(74, 144, 226), Color.FromArgb(242, 245, 249), Color.White, Color.FromArgb(35, 40, 48));
        public static ShowcaseTheme Mwwg { get; } = new("MWWG", Color.FromArgb(26, 72, 130), Color.FromArgb(194, 151, 42), Color.FromArgb(55, 132, 91), Color.FromArgb(245, 246, 241), Color.White, Color.FromArgb(35, 40, 48));
        public static ShowcaseTheme Ocb { get; } = new("OCB", Color.FromArgb(0, 101, 140), Color.FromArgb(119, 190, 207), Color.FromArgb(35, 143, 171), Color.FromArgb(239, 244, 246), Color.White, Color.FromArgb(35, 40, 48));
    }
}
