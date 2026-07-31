using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Vulcanizing_Shop.RootFolder
{
    internal class GridHelpers
    {
        internal static class GridHelper
        {

            public static DataGridView CreateGrid(string tableName, string orderBy = "Id ASC")
            {
                DataGridView tableGrid = new DataGridView { Dock = DockStyle.Fill };
                tableGrid.DataSource = DatabaseHelper.GetTable(tableName, orderBy);

                // Default: columns auto-size to fit content
                tableGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                // Force ItemName and BrandName to expand
                if (tableGrid.Columns.Contains("ItemName"))
                    tableGrid.Columns["ItemName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                if (tableGrid.Columns.Contains("BrandName"))
                    tableGrid.Columns["BrandName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;


                if (tableGrid.Columns.Contains("CompanyName"))
                    tableGrid.Columns["CompanyName."].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                // Styling
                tableGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                tableGrid.DefaultCellStyle.ForeColor = Color.Black;
                tableGrid.DefaultCellStyle.BackColor = Color.White;
                tableGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.MistyRose;

                tableGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.Ivory;
                tableGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                tableGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                tableGrid.EnableHeadersVisualStyles = false;

                typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.SetProperty,
                null, tableGrid, new object[] { true });

                // Context menu
                GridHelpers.AttachCopyIdContextMenu(tableGrid, "Id");

                return tableGrid;
            }
        }

     

        public static void AttachCopyIdContextMenu(DataGridView grid, string idColumnName = "Id")
        {
            

            
            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem copyIdItem = new ToolStripMenuItem("Copy ID");

            copyIdItem.Click += (s, e) =>
            {
                if (grid.CurrentRow != null)
                {
                    var idValue = grid.CurrentRow.Cells[idColumnName].Value.ToString();
                    Clipboard.SetText(idValue);
                    MessageBox.Show("ID copied to clipboard " + idValue);
                }
            };

            menu.Items.Add(copyIdItem);
            grid.ContextMenuStrip = menu;
        }
    }
}
