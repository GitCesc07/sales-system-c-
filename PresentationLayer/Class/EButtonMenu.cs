using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EntitiesLayer
{
    public class OptionButtonActive
    {
        public Button ButtonActive { get; set; }
        public string Label { get; set; }
    }
    public static class EButtonMenu
    {
        public static List<Button> ListButtons = new List<Button>();
        public static void AddButtonOption(Button button)
        {            
            ListButtons.Add(button);
        }

        public static List<OptionButtonActive> ListButtonsActive = new List<OptionButtonActive>();
        public static void AddButtonActiveOption(Button button, string label)
        {
            ListButtonsActive.Add(new OptionButtonActive { ButtonActive = button, Label = label });
        }
    }
}
