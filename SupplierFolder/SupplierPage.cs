using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.ItemFolder;
using Vulcanizing_Shop.RootFolder;
using Vulcanizing_Shop.SupplierFolder;
using static Vulcanizing_Shop.RootFolder.GridHelpers;

namespace Vulcanizing_Shop.SupplierFolder
{
    public partial class SupplierPage : UserControl
    {
        private DataGridView tableGrid;

        public SupplierPage()
        {
            InitializeComponent();

            SupplierPanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Supplier", "SupplierID ASC");
            SupplierPanel.Controls.Add(tableGrid);

            PlaceHolderHelper.AttachPlaceHolder(SearchItemTextBox, "Enter id or name");

            // Context menu
            GridHelpers.AttachCopyIdContextMenu(tableGrid, "SupplierID");


        }

        private void SupplierPanel_Load(object sender, EventArgs e)
        {

        }

        private void SupplierPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SupplierPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(SupplierPanel, new CreateSupplier());
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(SupplierPanel, new EditSupplier());
        }

        private void copySupplierIDToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void TopPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(SupplierPanel, new DeleteSupplier());
        }
    }
}
