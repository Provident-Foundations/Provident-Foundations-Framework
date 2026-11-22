using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Design;
using System.Runtime.Versioning;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides a panel will collapsible content,
/// </summary>
[SupportedOSPlatform("windows")]
public partial class CollapsiblePanel : ProvidentContainerPanel
{
    #region Private Member Declarations
    private bool _isCollapsed;
    private int _uncollapsedHeight;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="CollapsiblePanel"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public CollapsiblePanel()
    {
        InitializeComponent();
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            components?.Dispose();
        }

        components = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the height of this control, in pixels.
    /// </summary>
    [Category("Layout")]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Description("Gets or sets the height of the control, when not collapsed.")]
    public new int Height
    {
        get
        {
            return base.Height;
        }
        set
        {
            _uncollapsedHeight = value;
            if (_isCollapsed)
            {
                base.Height = 20;
            }
            else
            {
                base.Height = value;
            }
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the text displayed as the caption on the panel.
    /// </summary>
    /// <value>
    /// A string containing the text value to be displayed.
    /// </value>
    [Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), SettingsBindable(true),
     Bindable(true),
     AllowNull(),
     Localizable(true),
     Category("Appearance"),
     DefaultValue(""),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
     Description("The text to be displayed in the title section."),
     Browsable(true)]
    public string PanelCaption
    {
        get
        {
            return PanelTitle.Text;
        }
        set
        {
            PanelTitle.Text = value;
            Invalidate();
        }
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// 
    /// </summary>
    protected override void AssignEventHandlers()
    {
        CollapseExpandButton.Click += HandleExpandCollapseClicked;
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void RemoveEventHandlers()
    {
        CollapseExpandButton.Click -= HandleExpandCollapseClicked;
    }
    #endregion

    #region Public Methods / Functions
    #endregion

    #region Private Event Handlers
    private void HandleExpandCollapseClicked(object? sender, EventArgs e)
    {
        _isCollapsed = !_isCollapsed;
        if (_isCollapsed)
        {
            CollapseExpandButton.ImageIndex = 0;
            _uncollapsedHeight = Height;
            Height = 20;
        }
        else
        {
            CollapseExpandButton.ImageIndex = 1;
            Height = _uncollapsedHeight;
        }
    }
    #endregion

    #region Private Methods / Functions

    #endregion


}
