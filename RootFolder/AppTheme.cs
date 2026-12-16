using System.Drawing;
using System.Windows.Forms;

namespace Vulcanizing_Shop.RootFolder
{
    internal static class AppTheme
    {
        public static readonly Color Sidebar = Color.FromArgb(38, 21, 27);
        public static readonly Color Primary = Color.FromArgb(139, 14, 22);
        public static readonly Color Accent = Color.FromArgb(232, 180, 104);
        public static readonly Color PageBackground = Color.FromArgb(246, 247, 249);
        public static readonly Color Surface = Color.White;
        public static readonly Color Text = Color.FromArgb(42, 38, 40);
        public static readonly Color MutedText = Color.FromArgb(106, 99, 102);

        public static void StyleNavigationButton(Button button, bool selected = false)
        {
            button.BackColor = selected ? Primary : Sidebar;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 34, 43);
            button.FlatAppearance.MouseDownBackColor = Primary;
            button.Font = new Font("Segoe UI Semibold", 10F);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(16, 0, 8, 0);
            button.Cursor = Cursors.Hand;
            button.Margin = new Padding(0, 2, 0, 2);
            button.Width = 218;
            button.Height = 44;
            button.UseVisualStyleBackColor = false;
        }

        public static void StylePrimaryButton(Button button)
        {
            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(168, 25, 35);
            button.Font = new Font("Segoe UI Semibold", 9.5F);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = Surface;
            button.ForeColor = Primary;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(215, 201, 203);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 244, 245);
            button.Font = new Font("Segoe UI Semibold", 9.5F);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowTemplate.Height = 34;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(252, 232, 222);
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 246, 246);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 38;
        }

        public static void StylePage(UserControl page)
        {
            page.BackColor = PageBackground;
            page.Font = new Font("Segoe UI", 9.5F);
            StyleControls(page);
        }

        private static void StyleControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button button)
                    StylePrimaryButton(button);
                else if (control is DataGridView grid)
                    StyleGrid(grid);
                else if (control is Panel panel)
                    panel.BackColor = Surface;

                if (control.HasChildren)
                    StyleControls(control);
            }
        }
    }
}
