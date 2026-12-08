using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MediTrack.Admin   // keep the same namespace as Reports.cs
{
    // Shared by Reports and Audit Logs, so the export is written once.
    public static class ExportHelper
    {
        public static void ExportGridToCsv(DataGridView grid, string baseName)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show("There is nothing to export. Generate the report first.", "Export CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = $"{baseName}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;   // user cancelled

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", grid.Columns.Cast<DataGridViewColumn>().Select(c => Csv(c.HeaderText))));
                foreach (DataGridViewRow row in grid.Rows)
                    sb.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => Csv(c.Value))));

                // UTF8 with a BOM so Excel reads accents and symbols correctly.
                File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));

                MessageBox.Show("Export complete.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)   // for example, the file is already open in Excel
            {
                MessageBox.Show($"Could not save the file:\n{ex.Message}", "Export CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Always quoted, with any inner quote doubled, so commas in names can't break the columns.
        private static string Csv(object value)
        {
            string s = value?.ToString() ?? "";
            // A cell starting with = + - @ can run as a formula when opened in Excel; the apostrophe stops that.
            if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
    }
}