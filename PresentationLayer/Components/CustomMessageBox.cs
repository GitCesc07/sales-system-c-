using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Components
{
    public class CustomMessageBox: System.Windows.Forms.Form
    {
        private Color accentColor;
        private Color headerColor;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblMessage;
        private PictureBox picIcon;
        private FlowLayoutPanel pnlButtons;

        private const int BorderRadius = 12;

        private void SetTheme(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Information:
                    accentColor = Color.FromArgb(28, 145, 65);
                    headerColor = Color.FromArgb(25, 130, 55);
                    break;

                case MessageBoxIcon.Warning:
                    accentColor = Color.FromArgb(230, 126, 34);
                    headerColor = Color.FromArgb(220, 105, 20);
                    break;

                case MessageBoxIcon.Error:
                    accentColor = Color.FromArgb(230, 57, 70);
                    headerColor = Color.FromArgb(231, 29, 50);
                    break;

                default:
                    accentColor = Color.FromArgb(35, 105, 190);
                    headerColor = Color.FromArgb(25, 80, 155);
                    break;
            }
        }

        private CustomMessageBox(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            SetTheme(icon);

            Text = title;
            Size = new Size(460, 240);
            StartPosition = FormStartPosition.CenterParent;

            FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.White;
            ShowInTaskbar = false;
            DoubleBuffered = true;

            InitializeCustomUI(message, title, icon, buttons);
        }

        private void InitializeCustomUI(string message, string title, MessageBoxIcon icon, MessageBoxButtons buttons)
        {
            // Encabezado
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = headerColor
            };

            lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 0),
                Size = new Size(370, 48),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnClose = new Button
            {
                Text = "×",
                ForeColor = Color.White,
                BackColor = headerColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 16),
                Size = new Size(45, 48),
                Dock = DockStyle.Right,
                Cursor = Cursors.Hand
            };

            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);

            // Icono
            picIcon = new PictureBox
            {
                Image = GetIconImage(icon),
                Size = new Size(65, 65),
                Location = new Point(30, 85),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            // Mensaje
            lblMessage = new Label
            {
                Text = message,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(55, 65, 81),
                Location = new Point(115, 80),
                Size = new Size(310, 85),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Panel de botones
            pnlButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 10, 20, 10),
                BackColor = Color.White
            };

            Controls.Add(lblMessage);
            Controls.Add(picIcon);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);

            CreateButtons(buttons);

            // Bordes redondeados
            ApplyRoundedCorners();
        }

        private string GetIconSymbol(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Information:
                    return "✓";

                case MessageBoxIcon.Warning:
                    return "!";

                case MessageBoxIcon.Error:
                    return "×";

                default:
                    return "?";
            }
        }

        private void CreateButtons(MessageBoxButtons buttons)
        {
            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    AddButton("Aceptar", DialogResult.OK, true);
                    break;

                case MessageBoxButtons.OKCancel:
                    AddButton("Aceptar", DialogResult.OK, true);
                    AddButton("Cancelar", DialogResult.Cancel, false);
                    break;

                case MessageBoxButtons.YesNo:
                    AddButton("Sí", DialogResult.Yes, true);
                    AddButton("No", DialogResult.No, false);
                    break;

                case MessageBoxButtons.YesNoCancel:
                    AddButton("Sí", DialogResult.Yes, true);
                    AddButton("No", DialogResult.No, false);
                    AddButton("Cancelar", DialogResult.Cancel, false);
                    break;

                case MessageBoxButtons.RetryCancel:
                    AddButton("Reintentar", DialogResult.Retry, true);
                    AddButton("Cancelar", DialogResult.Cancel, false);
                    break;

                default:
                    AddButton("Aceptar", DialogResult.OK, true);
                    break;
            }
        }

        private void AddButton(string text, DialogResult result, bool primary)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(110, 38),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                BackColor = primary
                    ? accentColor
                    : Color.FromArgb(240, 242, 245),
                ForeColor = primary
                    ? Color.White
                    : Color.FromArgb(45, 55, 65),
                Margin = new Padding(6, 0, 0, 0)
            };

            button.FlatAppearance.BorderSize = 0;

            button.Click += (s, e) =>
            {
                DialogResult = result;
                Close();
            };

            pnlButtons.Controls.Add(button);

            if (primary)
                AcceptButton = button;

            if (result == DialogResult.Cancel)
                CancelButton = button;
        }

        private void ApplyRoundedCorners()
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                int radius = BorderRadius;

                path.AddArc(0, 0, radius, radius, 180, 90);

                path.AddArc(
                    Width - radius, 0,
                    radius, radius, 270, 90);

                path.AddArc(
                    Width - radius, Height - radius,
                    radius, radius, 0, 90);

                path.AddArc(
                    0, Height - radius,
                    radius, radius, 90, 90);

                path.CloseFigure();

                Region = new Region(path);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ApplyRoundedCorners();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000;
                return cp;
            }
        }

        public static DialogResult Show( string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon, IWin32Window owner = null)
        {
            using (CustomMessageBox form = new CustomMessageBox(
                message,
                title,
                buttons,
                icon))
            {
                if (owner == null)
                {
                    form.StartPosition = FormStartPosition.CenterScreen;
                    return form.ShowDialog();
                }

                return form.ShowDialog(owner);
            }
        }

        private Image GetIconImage(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Information:
                    return Properties.Resources.success;

                case MessageBoxIcon.Warning:
                    return Properties.Resources.warning;

                case MessageBoxIcon.Error:
                    return Properties.Resources.error;

                default:
                    return Properties.Resources.question;
            }
        }
    }
}
