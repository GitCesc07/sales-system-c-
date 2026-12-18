using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.Class
{
    public class BarCodeLabel
    {
        public string Barcode { get; set; }
    }
    public static class BarCodeFunctions
    {
        public static List<BarCodeLabel> GenerateNumberLabel(string barCode, int quantityBarCode)
        {
            return Enumerable.Range(0, quantityBarCode)
                .Select(c => new BarCodeLabel
                {
                    Barcode = barCode
                }).ToList();
        }
    }
}
