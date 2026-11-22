using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Design;
using Provident.Foundations.WinForms.Controls.Inheritable;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides a simple control to use as a title or section header.
/// </summary>
/// <seealso cref="UserControl" />
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public partial class SectionTitleHeader : ProvidentControlBase
{
    #region Private Constants		
    /// <summary>
    /// The default text.
    /// </summary>
    private const string DefaultText = @"(Header)";
    #endregion

    #region Constructor / Dispose Methpds
    /// <summary>
    /// Initializes a new instance of the <see cref="SectionTitleHeader"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public SectionTitleHeader()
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
    /// Gets or sets the font of the text displayed by the control.
    /// </summary>
    /// <returns>
    /// The <see cref="T:System.Drawing.Font" /> to apply to the text displayed by the control. The default
    /// is the value of the <see cref="P:System.Windows.Forms.Control.DefaultFont" /> property.
    /// </returns>
    [Description("Gets or sets font settings applied to the control."),
     Browsable(true),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
     AllowNull(),
     Category("Appearance"),
     Localizable(true),
     AmbientValue(null)]
    public override Font Font
    {
        get
        {
            return base.Font;
        }
        set
        {
            base.Font = value;
            if (TitleLabel is not null)
            {
                TitleLabel.Font = value;
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the control's foreground color.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> structure indicating the color.
    /// </value>
    [Description("Gets or sets the foreground color for the control."),
     Browsable(true),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
     AllowNull(),
     DefaultValue(typeof(Color)),
     Category("Appearance"),
     Localizable(true),
     AmbientValue(null)]
    public override Color ForeColor 
    { 
        get => base.ForeColor;
        set
        {
            base.ForeColor = value;
            if (TitleLabel is not null)
            {
                TitleLabel.ForeColor = value;
                DividerLine.ForeColor = value;
            }
        }
    }
    /// <summary>
    /// Gets or sets the text associated with this control.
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
    public override string Text
    {
        get => TitleLabel.Text;
        set
        {
            if (TitleLabel is not null)
            {
                TitleLabel.Text = value;
                OnTextChanged(EventArgs.Empty);
                Invalidate();
            }
        }
    }

    /// <summary>
    ///  Indicates whether the user can give the focus to this control using the TAB
    ///  key. This property is read-only.
    /// </summary>
    [Category("Behavior")]
    [DefaultValue(false)]
    [Description("Indicates whether the user can give the focus to this control using the TAB key.")]
    public new bool TabStop
    {
        get => false;
        set
        {
            base.TabStop = false;
        }
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    protected override void InitializeDataContent()
    {
        if (TitleLabel.Text.Length == 0)
        {
            TitleLabel.Text = DefaultText;
        }
    }
}
