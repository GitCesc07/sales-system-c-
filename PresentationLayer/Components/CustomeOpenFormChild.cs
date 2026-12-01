using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Components
{
    public static class CustomeOpenFormChild
    {
        public static DialogResult OpenModal(System.Windows.Forms.Form formulario, IWin32Window parent)
        {
            formulario.ShowInTaskbar = false;
            formulario.StartPosition = FormStartPosition.CenterParent;

            formulario.FormBorderStyle = FormBorderStyle.FixedSingle;
            formulario.MaximizeBox = false;
            formulario.MinimizeBox = false;

            return formulario.ShowDialog(parent);
        }

        public static void OpenForm(System.Windows.Forms.Form formulario, Panel panelForms)
        {
            if (panelForms.Controls.Count > 0)
            {
                panelForms.Controls.Clear();
            }

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelForms.Controls.Add(formulario);
            panelForms.Tag = formulario;

            formulario.Show();
        }
    }
}
