using System.Drawing;

namespace KitabxanaPlus;

internal static class UiTheme
{
    public static readonly Color Ink = Color.FromArgb(28, 43, 62);
    public static readonly Color Muted = Color.FromArgb(112, 128, 145);
    public static readonly Color Teal = Color.FromArgb(18, 133, 119);
    public static readonly Color TealDark = Color.FromArgb(12, 103, 94);
    public static readonly Color Canvas = Color.FromArgb(244, 247, 250);
    public static readonly Color Line = Color.FromArgb(229, 235, 240);
    public static readonly Color Red = Color.FromArgb(193, 69, 69);

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Line;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9);
        grid.ColumnHeadersHeight = 38;
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 244, 240);
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        grid.DefaultCellStyle.Padding = new Padding(7, 3, 4, 3);
        grid.RowTemplate.Height = 36;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static void StyleButton(Button button, bool primary = false, bool danger = false)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = primary || danger ? Teal : Line;
        button.FlatAppearance.BorderSize = primary || danger ? 0 : 1;
        button.BackColor = danger ? Red : primary ? Teal : Color.White;
        button.ForeColor = primary || danger ? Color.White : Ink;
        button.Font = new Font("Segoe UI Semibold", 9.5f);
        button.Cursor = Cursors.Hand;
    }
}
