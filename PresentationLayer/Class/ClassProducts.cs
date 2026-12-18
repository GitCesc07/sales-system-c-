using PresentationLayer.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Class
{
    public static class ClassProducts
    {
        public static decimal FnCalculateUtily(decimal priceBuys, decimal utility)
        {
            decimal percentage = (100m - utility) / 100m;

            if (percentage == 0m)
                return 0;

            decimal value = priceBuys / percentage;
            return Math.Round(value, 2, MidpointRounding.ToEven);
        }
        public static decimal FnCalculatePrice(decimal priceBuys, decimal price)
        {
            decimal value = price - priceBuys;
            decimal resultAvg = value / price;
            decimal result = resultAvg * 100m;
            return Math.Round(result, 2, MidpointRounding.ToEven);
        }

        public static void FnConfigCalculate(TextBox txtUtility, TextBox txtPrice, TextBox txtCost)
        {
            bool Calculate = false;
            decimal Cost, Utility, Price;


            txtUtility.TextChanged += (sender, e) =>
            {
                if (Calculate) return;
                if (!decimal.TryParse(txtCost.Text, out Cost) || Cost <= 0)
                {
                    CustomMessageBox.Show("Debes de agregar el costo del producto", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (decimal.TryParse(txtUtility.Text, out Utility))
                {
                    Calculate = true;

                    Price = FnCalculateUtily(Cost, Utility);
                    txtPrice.Text = Price.ToString();
                    Calculate = false;
                }
            };

            txtPrice.TextChanged += (sender, e) =>
            {
                if (Calculate) return;
                if (!decimal.TryParse(txtCost.Text, out Cost) || Cost <= 0) return;
                if (decimal.TryParse(txtPrice.Text, out Price))
                {
                    Calculate = true;

                    Utility = FnCalculatePrice(Cost, Price);
                    txtUtility.Text = Utility.ToString() + "%";
                    Calculate = false;
                }
            };
        }
    }
}
