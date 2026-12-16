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

                // Force ItemName and BrandName to expand
                if (tableGrid.Columns.Contains("ItemName"))
                    tableGrid.Columns["ItemName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                if (tableGrid.Columns.Contains("BrandName"))
                    tableGrid.Columns["BrandName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;


                if (tableGrid.Columns.Contains("CompanyName"))
                    tableGrid.Columns["CompanyName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                AppTheme.StyleGrid(tableGrid);

                typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.SetProperty,
                null, tableGrid, new object[] { true });

                
                

                return tableGrid;
            }
        }

     

        public static void AttachCopyIdContextMenu(DataGridView grid, string idColumnName)
        {
            
            
            ContextMenuStrip menu = new ContextMenuStrip();


            ToolStripMenuItem copyId = new ToolStripMenuItem("Copy ID");



            copyId.Click += (s, e) =>
            {
                if (grid.CurrentRow != null && grid.Columns.Contains(idColumnName))
                {
                    var idValue = grid.CurrentRow.Cells[idColumnName].Value?.ToString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(idValue))
                        return;
                    Clipboard.SetText(idValue);
                    MessageBox.Show("ID copied to clipboard " + idValue);
                }
            };

            


            menu.Items.Add(copyId);
            grid.ContextMenuStrip = menu;
        }
    }
}
