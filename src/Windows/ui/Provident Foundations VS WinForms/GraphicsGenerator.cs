namespace Provident.Foundations.VisualStudio.Win32.UI;

/// <summary>
/// Provides static methods and functions for general graphics creation routines.
/// </summary>
public static class GraphicsGenerator
{
    /// <summary>
    /// Defines the color of the shape used in information icons.
    /// </summary>
    public static Color InformationColor = Color.FromArgb(45, 111, 181);

    private readonly static SolidBrush _infoShapeBrush = new(InformationColor);
    private readonly static Pen _infoPen = new Pen(Color.White, 2);

    /// <summary>
    /// Generates a 16 x 16 image to display the status.
    /// </summary>
    /// <param name="color">
    /// The <see cref="Color"/> of the image's main shape's background.
    /// </param>
    /// <param name="error">
    /// A value indicating whether the image represents information or an error.
    /// </param>
    /// <returns>
    /// A <see cref="Bitmap"/> of 16 x 16 pixels to be displays as an icon.
    /// </returns>
    public static Bitmap CreateStatusIcon(Color color, bool error)
    {
        // Create the bitmap and its graphics handles.
        Bitmap bitmap = new(16, 16);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Paint the background transparent.
        graphics.Clear(Color.Transparent);

        // Draw the image in the specified color.
        using SolidBrush brush = new(color);
        graphics.FillEllipse(brush, 1, 1, 14, 14);
        using Pen pen = new(Color.White, 2);

        // Draws a simple image based on "information" or "error" status.
        graphics.DrawLine(pen, error ? 5 : 4, 8, error ? 11 : 8, error ? 8 : 12);
        if (error)
        {
            graphics.DrawLine(pen, 8, 5, 8, 9);
            graphics.FillEllipse(Brushes.White, 7, 11, 2, 2);
        }

        return bitmap;
    }

    /// <summary>
    /// Generates a 16 x 16 image to display an "information" icon.
    /// </summary>
    /// <returns>
    /// A <see cref="Bitmap"/> of 16 x 16 pixels to be displays as an icon.
    /// </returns>
    public static Bitmap CreateInformationIcon()
    {
        // Create the bitmap and graphics handles.
        Bitmap bitmap = new(16, 16);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Create the transparent background.
        graphics.Clear(Color.Transparent);

        // Draw a circle in the specified color.
        graphics.FillEllipse(_infoShapeBrush, 1, 1, 14, 14);

        // Draw the "i".
        graphics.DrawLine(_infoPen, 8, 7, 8, 12);
        graphics.FillEllipse(Brushes.White, 7, 4, 2, 2);

        return bitmap;
    }

    /// <summary>
    /// Creates an icon to represent a file.
    /// </summary>
    /// <returns>
    /// A 16 x 16 bitmap icon to represent a file entry.
    /// </returns>
    public static Bitmap CreateFileIcon()
    {
        Bitmap bitmap = new(16, 16);
        using Graphics graphics = Graphics.FromImage(bitmap);
        using SolidBrush brush = new(Color.FromArgb(110, 110, 110));
        graphics.Clear(Color.Transparent);
        graphics.FillRectangle(Brushes.White, 3, 1, 9, 14);
        graphics.FillPolygon(brush, [new Point(9, 1), new Point(12, 4), new Point(9, 4)]);
        graphics.DrawRectangle(Pens.Gray, 3, 1, 9, 14);
        graphics.DrawLine(Pens.Gray, 5, 7, 11, 7);
        graphics.DrawLine(Pens.Gray, 5, 10, 11, 10);
        graphics.DrawLine(Pens.Gray, 5, 13, 9, 13);
        return bitmap;
    }

}
