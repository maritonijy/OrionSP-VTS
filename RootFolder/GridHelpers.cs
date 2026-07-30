using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vulcanizing_Shop.RootFolder
{
    internal class GridHelpers
    {
        internal static class GridHelper
        {

            public static DataGridView CreateGrid(string tableName, string orderBy = "Id ASC")
            {
                DataGridView itemGrid = new DataGridView { Dock = DockStyle.Fill };
                itemGrid.DataSource = DatabaseHelper.GetTable(tableName, orderBy);

                // Default: columns auto-size to fit content
                itemGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                // Force ItemName and BrandName to expand
                if (itemGrid.Columns.Contains("ItemName"))
                    itemGrid.Columns["ItemName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                if (itemGrid.Columns.Contains("BrandName"))
                    itemGrid.Columns["BrandName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                // Styling
                itemGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                itemGrid.DefaultCellStyle.ForeColor = Color.Black;
                itemGrid.DefaultCellStyle.BackColor = Color.White;
                itemGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.MistyRose;

                itemGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.Ivory;
                itemGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                itemGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                itemGrid.EnableHeadersVisualStyles = false;

                // Context menu
                GridHelpers.AttachCopyIdContextMenu(itemGrid, "Id");

                return itemGrid;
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
