using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Class
{
    public class OptionsTextBox
    {
        public int Id { get; set; }
        public TextBox Fields { get; set; }
        public string Name { get; set; }
        public string Values { get; set; }
    }
    public class OptionsMaskedtextBox : OptionsTextBox
    {
        public MaskedTextBox FieldsMasktextBox { get; set; }
    }
    public class CheckboxChecked : OptionsTextBox
    {
        public CheckBox FieldsCheckbox { get; set; }
    }

    public static class ClassRepeat
    {
        public const string MessageShow = "VENDANA - POS";

        public static string ConvertDatetime(DateTime dateTime)
        {
            string nameDay = dateTime.ToString("dddd", new CultureInfo("es-ES"));
            string day = dateTime.Day.ToString();
            string month = dateTime.Month.ToString();
            string year = dateTime.Year.ToString();

            return $"{nameDay}, {day}/{month}/{year}";
        }
        public static bool FnComparatePassword(string Password, string ConfirmPassword)
        {
            bool ValueReturn = true;
            if (Password != ConfirmPassword)
            {
                return false;
            }
            return ValueReturn;
        }

        public static List<OptionsTextBox> ListInputs = new List<OptionsTextBox>();
        public static void AddOption(int id, TextBox fields, string name, string values)
        {
            var existsValue = ListInputs.FirstOrDefault(x => x.Id == id);

            if (existsValue != null)
            {
                existsValue.Values = values;
            }
            else
            {
                ListInputs.Add(new OptionsTextBox { Id = id, Fields = fields, Name = name, Values = values });
            }
        }

        public static List<OptionsMaskedtextBox> ListInputsMaskTextBox = new List<OptionsMaskedtextBox>();
        public static void AddOptionMaskedtextBox(int id, MaskedTextBox fields, string name, string values)
        {
            var existsValue = ListInputsMaskTextBox.FirstOrDefault(x => x.Id == id);

            if (existsValue != null)
            {
                existsValue.Values = values;
            }
            else
            {
                ListInputsMaskTextBox.Add(new OptionsMaskedtextBox { Id = id, FieldsMasktextBox = fields, Name = name, Values = values });
            }
        }

        public static List<CheckboxChecked> ListCheckBox = new List<CheckboxChecked>();
        public static void AddCheckBox(int id, CheckBox fields, string name)
        {
            ListCheckBox.Add(new CheckboxChecked { Id = id, FieldsCheckbox = fields, Name = name });
        }

        public static void ShowOrHidePassword(CheckBox checkBox, TextBox textBox)
        {
            if (checkBox.Checked == true)
            {
                textBox.UseSystemPasswordChar = false;
            }
            else
            {
                textBox.UseSystemPasswordChar = true;
            }
        }
    }
}
