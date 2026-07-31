using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.SupplierFolder;
using Vulcanizing_Shop.RootFolder;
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
    }
}
