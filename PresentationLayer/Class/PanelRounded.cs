using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PresentationLayer.Controls.Class
{
    public static class Rounded
    {
        public static void SetRounded(Control control, int radius)
        {
            void UpdateRegion()
            {
                if (control.Width <= 0 || control.Height <= 0)
                    return;

                int r = Math.Min(radius,
                    Math.Min(control.Width, control.Height) / 2);

                int diameter = r * 2;

                GraphicsPath path = new GraphicsPath();

                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(
                    control.Width - diameter, 0,
                    diameter, diameter, 270, 90);

                path.AddArc(
                    control.Width - diameter,
                    control.Height - diameter,
                    diameter, diameter, 0, 90);

                path.AddArc(
                    0, control.Height - diameter,
                    diameter, diameter, 90, 90);

                path.CloseFigure();

                Region oldRegion = control.Region;

                control.Region = new Region(path);

                oldRegion?.Dispose();
            }

            control.Resize += (s, e) => UpdateRegion();

            UpdateRegion();
        }

        public static void PropertiesButton(Button button, int border, bool backColor, int R, int G, int B, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = border;
            button.UseVisualStyleBackColor = backColor;

            button.BackColor = Color.FromArgb(R, G, B);
            button.ForeColor = color;
        }
    }
}
