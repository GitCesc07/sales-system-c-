using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Class
{
    public static class ValidationsTextBox
    {
        public static void OnlyNumbers(TextBox textbox)
        {
            textbox.KeyPress += Textbox_NumbersKeyPress;
        }

        private static void Textbox_NumbersKeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static void OnlyDecimal(TextBox textbox)
        {
            textbox.KeyPress += (sender, e) =>
            {
                if (char.IsControl(e.KeyChar))
                    return;

                char separator =
                    CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];

                if (char.IsDigit(e.KeyChar))
                    return;

                if (e.KeyChar == separator &&
                    !textbox.Text.Contains(separator))
                    return;

                e.Handled = true;
            };
        }

        public static void OnlyLetters(TextBox textbox)
        {
            textbox.KeyPress += Textbox_LettersKeyPress;
        }

        private static void Textbox_LettersKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static void OnlyLettersAndNumbers(TextBox textbox)
        {
            textbox.KeyPress += Textbox_LettersAndNumberKeypress;
        }

        private static void Textbox_LettersAndNumberKeypress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
