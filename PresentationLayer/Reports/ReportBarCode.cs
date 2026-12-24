using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Telerik.Reporting;
using Telerik.Reporting.Drawing;
using PresentationLayer.Class;
using Telerik.Reporting.Barcodes;

namespace PresentationLayer.Reports
{
    /// <summary>
    /// Summary description for ReportBarCode.
    /// </summary>
    public partial class ReportBarCode : Telerik.Reporting.Report
    {
        public ReportBarCode()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();

            //
            // TODO: Add any constructor code after InitializeComponent call
            //

        }
        public ReportBarCode(string code, int quantity)
        : this()
        {
            this.DataSource =
                BarCodeFunctions.GenerateNumberLabel(
                    code,
                    quantity
                );
        }
    }
}