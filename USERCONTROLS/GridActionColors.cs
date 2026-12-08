using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS
{
    internal static class GridActionColors
    {
        internal static void FormatViewButton(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is DataGridView grid && e.RowIndex >= 0 && e.ColumnIndex >= 0
                && grid.Columns[e.ColumnIndex].Name == "btnView")
            {
                SetButtonColors(e.CellStyle, Color.FromArgb(18, 52, 86), Color.White);
            }
        }

        internal static void SetButtonColors(DataGridViewCellStyle style, Color backgroundColor, Color textColor)
        {
            style.BackColor = backgroundColor;
            style.ForeColor = textColor;
            style.SelectionBackColor = backgroundColor;
            style.SelectionForeColor = textColor;
        }
    }
}
