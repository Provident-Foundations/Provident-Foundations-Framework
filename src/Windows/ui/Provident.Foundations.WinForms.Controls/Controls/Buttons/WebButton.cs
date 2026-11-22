using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Provident.Foundations.WinForms.Controls.Buttons;

/// <summary>
/// Provides a website-like button control.
/// </summary>
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public class WebButton : Button
{
    #region Public Events
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// Is hovering flag.
    /// </summary>
    private bool _hover;
    /// <summary>
    /// Is pressed flag.
    /// </summary>
    private bool _pressed;

    /// <summary>
    /// Default hover background color.
    /// </summary>
    private Color _hoverBackgroundColor = Color.FromArgb(0, 150, 255);

    /// <summary>
    /// Default pressed background color.
    /// </summary>
    private Color _pressedBackgroundColor = Color.FromArgb(0, 90, 180);

    /// <summary>
    /// Default hover text color.
    /// </summary>
    private Color _hoverForegroundColor = Color.White;

    /// <summary>
    /// Default pressed text color.
    /// </summary>
    private Color _pressedForegroundColor = Color.White;

    /// <summary>
    /// The radius value for the button corners.
    /// </summary>
    private int _cornerRadius = 6;

    /// <summary>
    /// Brush for painting the background.
    /// </summary>
    private SolidBrush? _normalBackgroundBrush;

    /// <summary>
    /// Brush for painting the background.
    /// </summary>
    private SolidBrush? _hoverBackgroundBrush;

    /// <summary>
    /// Brush for painting the background.
    /// </summary>
    private SolidBrush? _pressedBackgroundBrush;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="WebButton"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public WebButton()
    {
        DoubleBuffered = true;
        Cursor = Cursors.Hand;

        Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        Size = new Size(110, 36);

        _normalBackgroundBrush = new SolidBrush(BackColor);
        _hoverBackgroundBrush = new SolidBrush(_hoverBackgroundColor);
        _pressedBackgroundBrush = new SolidBrush(_pressedBackgroundColor);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            _normalBackgroundBrush?.Dispose();
            _pressedBackgroundBrush?.Dispose();
            _hoverBackgroundBrush?.Dispose();
        }

        _normalBackgroundBrush = null;
        _pressedBackgroundBrush = null;
        _hoverBackgroundBrush = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the background color of this control. This is an ambient property and will 
    /// always return a non-null value.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> indicating the normal background color.
    /// </value>
    [Category("Appearance"),
     Description("The color of the button's background."),
     Browsable(true),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override Color BackColor
    {
        get
        {
            return base.BackColor;
        }
        set
        {
            if (value != base.BackColor)
            {
                _normalBackgroundBrush?.Dispose();
                _normalBackgroundBrush = null;
                base.BackColor = value;
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the color of the background when hovered over.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> structure indicating the color to use.
    /// </value>
    [Browsable(true),
     Category("Appearance"),
     Description("Specifies the background of the button when hovered over."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BackColorHover
    {
        get => _hoverBackgroundColor;
        set
        {
            if (_hoverBackgroundColor != value)
            {
                _hoverBackgroundBrush?.Dispose();
                _hoverBackgroundBrush = null;
                _hoverBackgroundColor = value;
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the color of the background when pressed.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> structure indicating the color to use.
    /// </value>
    [Browsable(true),
     Category("Appearance"),
     Description("Specifies the background of the button when pressed."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BackColorPressed
    {
        get => _pressedBackgroundColor;
        set
        {
            if (_pressedBackgroundColor != value)
            {
                _pressedBackgroundBrush?.Dispose();
                _pressedBackgroundBrush = null;
                _pressedBackgroundColor = value;
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the radius (in pixels) of the corner curves.
    /// </summary>
    /// <value>
    /// An integer specifying the radius, in pixels.
    /// </value>
    [Browsable(true),
     Category("Appearance"),
     Description("Specifies the size of the button corners' radius, in pixels."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = System.Math.Max(0, value);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the text color of this control. This is an ambient property and will 
    /// always return a non-null value.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> indicating the normal text color.
    /// </value>
    [Category("Appearance"),
     Description("The color of the button's text."),
     Browsable(true),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override Color ForeColor
    {
        get
        {
            return base.ForeColor;
        }
        set
        {
            if (value != base.ForeColor)
            {
                base.ForeColor = value;
                Invalidate();
            }
        }
    }


    /// <summary>
    /// Gets or sets the color of the background when hovered over.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> structure indicating the color to use.
    /// </value>
    [Browsable(true),
     Category("Appearance"),
     Description("Specifies the foreground text of the button when hovered over."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ForeColorHover
    {
        get => _hoverForegroundColor;
        set 
        { 
            if (_hoverForegroundColor != value)
            {
                _hoverForegroundColor = value;
                Invalidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the color of the text when the button is pressed.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> structure indicating the color to use.
    /// </value>
    [Browsable(true),
     Category("Appearance"),
     Description("Specifies the foreground text when the button is pressed."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ForeColorPressed
    {
        get => _pressedForegroundColor;
        set
        {
            if (_pressedForegroundColor != value)
            {
                _pressedForegroundColor = value;
                Invalidate();
            }
        }
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Raises the <see cref="Control.MouseEnter"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    /// <summary>
    /// Raises the <see cref="Control.MouseLeave"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    /// <summary>
    /// Raises the <see cref="Control.MouseDown"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnMouseDown(e);
    }

    /// <summary>
    /// Raises the <see cref="Control.MouseUp"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (_pressed)
        {
            _pressed = false;
            Invalidate();
        }
        base.OnMouseUp(e);
    }

    /// <summary>
    /// Paints the control.
    /// </summary>
    /// <param name="e">
    /// The <see cref="PaintEventArgs"/> event arguments instance containing the reference to the
    /// <see cref="Graphics"/> instance used for drawng the control.
    /// </param>
    protected override void OnPaint(PaintEventArgs e)
    {
        if (Visible)
        {
            SetDrawingQuality(e.Graphics);
            PerformControlPainting(e.Graphics);
        }
        base.OnPaint(e);
    }
    #endregion

    #region Private Methods / Functions
    private void PerformControlPainting(Graphics g)
    {
        // Clear the drawing area.
        g.Clear(GetParentBackgroundColor());

        // Calculate the initial rectangle.
        Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

        // Draw normally if the corner radius is not set;
        // otherwise, draw withing the calculted path.
        if (_cornerRadius < 1)
        {
            DrawAsRectangle(g, rect);
        }
        else
        {
            DrawWithRoundedCornersV2(g, rect);
        }
    }

    private void DrawWithRoundedCornersV2(Graphics g, Rectangle parentRectangle)
    {
        // Calculate the graphics path.
        //GraphicsPath drawingPath = CalculateRoundedRect(parentRectangle, _cornerRadius);

        SolidBrush fillBrush = GetOrCreateBackgroundBrush();
        try
        {
            g.FillRoundedRectangle(fillBrush, parentRectangle, new Size(_cornerRadius, _cornerRadius));
        }
        catch
        {

        }

        Pen borderPen = CreateBorderPen();
        try
        {
            g.DrawRoundedRectangle(borderPen, parentRectangle, new Size(_cornerRadius, _cornerRadius));
        }
        catch
        {

        }
        borderPen?.Dispose();

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            parentRectangle,
            GetTextColor(),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        );
    }
    private void DrawWithRoundedCorners(Graphics g, Rectangle parentRectangle)
    {
        // Calculate the graphics path.
        GraphicsPath drawingPath = CalculateRoundedRect(parentRectangle, _cornerRadius);

        SolidBrush fillBrush = GetOrCreateBackgroundBrush();
        try
        {
            g.FillPath(fillBrush, drawingPath);
        }
        catch
        {

        }

        Pen borderPen = CreateBorderPen();
        try
        {
            g.DrawPath(borderPen, drawingPath);
        }
        catch
        {

        }


        TextRenderer.DrawText(
            g,
            Text,
            Font,
            parentRectangle,
            GetTextColor(),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        );
        drawingPath.Dispose();
    }

    private void DrawAsRectangle(Graphics g, Rectangle parentRectangle)
    {
        SolidBrush fillBrush = GetOrCreateBackgroundBrush();
        try
        {
            g.FillRectangle(fillBrush, parentRectangle);
        }
        catch
        {

        }

        Pen borderPen = CreateBorderPen();
        try
        {
            g.DrawRectangle(borderPen, parentRectangle);
        }
        catch
        {

        }


        parentRectangle.Height += 3;
        TextRenderer.DrawText(
            g,
            Text,
            Font,
            parentRectangle,
            GetTextColor(),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        );
    }

    private SolidBrush GetOrCreateBackgroundBrush()
    {
        SolidBrush brushPtr;

        if (_pressed)
        {
            if (_pressedBackgroundBrush is null)
            {
                _pressedBackgroundBrush = new SolidBrush(_pressedBackgroundColor);
            }
            brushPtr = _pressedBackgroundBrush;
        }
        else if (_hover)
        {
            if (_hoverBackgroundBrush is null)
            {
                _hoverBackgroundBrush = new SolidBrush(_hoverBackgroundColor);

            }
            brushPtr = _hoverBackgroundBrush;
        }
        else
        {
            if (_normalBackgroundBrush is null)
            {
                _normalBackgroundBrush = new SolidBrush(BackColor);
            }
            brushPtr = _normalBackgroundBrush;
        }
        return brushPtr;
    }
    private Pen CreateBorderPen()
    {
        Pen penPtr;

        if (_hover)
        {
            penPtr = new Pen(ControlPaint.Dark(_hoverBackgroundColor));
        }
        else if (_pressed)
        {
            penPtr = new Pen(ControlPaint.Dark(_pressedBackgroundColor));
        }
        else
        {
            penPtr = new Pen(ControlPaint.Dark(BackColor));
        }
        
        return penPtr;
    }
    private Color GetTextColor()
    {
        Color color = ForeColor;

        if (_hover)
        {
            color = _hoverForegroundColor;
        }
        else if (_pressed)
        {
            color = _pressedForegroundColor;
        }
        return color;
    }
    private static GraphicsPath CalculateRoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        Size size = new(diameter, diameter);
        Rectangle arc = new(bounds.Location, size);
        GraphicsPath path = new();

        // top left
        path.AddArc(arc, 180, 90);
        // top right
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        // bottom right
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        // bottom left
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }
    /// <summary>
    /// Gets the parent container's background color used when clearing the drawing area.
    /// </summary>
    private Color GetParentBackgroundColor()
    {
        return Parent?.BackColor ?? Color.White;
    }
    /// <summary>
    /// Sets the drawing quality.
    /// </summary>
    /// <param name="g">
    /// The <see cref="Graphics"/> instance to be set.
    /// </param>
    private static void SetDrawingQuality(Graphics? g)
    {
        if (g != null)
        {
            // Set the drawing quality.
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }
    }
    #endregion
}