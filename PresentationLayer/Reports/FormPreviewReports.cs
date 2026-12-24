using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.Reporting;
using Telerik.Reporting.Processing;

namespace PresentationLayer.Reports
{
    public partial class FormPreviewReports : System.Windows.Forms.Form
    {
        private readonly string _code;
        private readonly int _quantity;     
        public FormPreviewReports(string code, int quantity)
        {
            InitializeComponent();
            _code = code;
            _quantity = quantity;

            reportViewerReport.Error += ReportViewer1_Error;
            this.Load += FormPreviewReport_Load;
        }

        private void ReportViewer1_Error(
    object sender,
    Telerik.Reporting.ErrorEventArgs e)
        {
            string error = e.Exception?.ToString()
                ?? "Telerik no proporcionó detalles de la excepción.";

            Debug.WriteLine(error);

            MessageBox.Show(
                error,
                "Error detallado de Telerik",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private void FormPreviewReport_Load(object sender, EventArgs e)
        {
            try
            {
                var reporte = new ReportBarCode(_code, _quantity);

                var source = new InstanceReportSource
                {
                    ReportDocument = reporte
                };

                // Mostrar en modo de impresión física
                reportViewerReport.ViewMode =
                    Telerik.ReportViewer.WinForms.ViewMode.PrintPreview;

                reportViewerReport.ReportSource = source;
                reportViewerReport.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Error al visualizar reporte"
                );
            }
        }
    }
}
