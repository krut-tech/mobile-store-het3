using System;
using System.Data;
using System.IO;
using AspNetCore.Reporting;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace mobile_store.Helpers
{
    public static class ReportHelper
    {
        public static void LoadInvoiceReport(int invoiceId, string connectionString = null)
        {
            if (connectionString == null)
                connectionString = @"Data Source=LAPTOP-QBUK3ICL\SQLEXPRESS;Initial Catalog=DBMobile;Integrated Security=True;";

            string query = @"
SELECT 
    p.pName AS ProductName,
    d.qty  AS Quantity,
    d.price AS Price,
    d.amount AS Total,
    m.adate AS Date,
    m.PersonName AS CustomerName,
    m.mainID AS InvoiceID
FROM tbldetail d
INNER JOIN tblProduct p ON d.proID = p.proID
INNER JOIN tblMain m ON d.dmainID = m.mainID
WHERE m.mainID = @InvoiceID
";

            DataTable dt = new DataTable();

            try
            {
                using (var con = new Microsoft.Data.SqlClient.SqlConnection(connectionString))
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(query, con))
                using (var da = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                    da.Fill(dt);
                }

                string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "InvoiceModern.rdlc");

                LocalReport report = new LocalReport(reportPath);
                report.AddDataSource("DataSet1", dt);

                var result = report.Execute(RenderType.Pdf, 1, null, string.Empty);

                string outDir = Path.Combine("C:\\", "Invoices");
                if (!Directory.Exists(outDir))
                    Directory.CreateDirectory(outDir);

                string outFile = Path.Combine(outDir, $"Invoice_{invoiceId}.pdf");
                File.WriteAllBytes(outFile, result.MainStream);

                MessageBox.Show($"Invoice exported successfully!\nSaved to: {outFile}", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                throw new Exception("ReportHelper.LoadInvoiceReport failed: " + ex.Message, ex);
            }
        }
    }
}
