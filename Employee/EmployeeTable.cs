using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.RootFolder;
using Vulcanizing_Shop.SupplierFolder;
using static Vulcanizing_Shop.RootFolder.GridHelpers;

namespace Vulcanizing_Shop.Employee
{
    public partial class EmployeeTable : UserControl
    {
        private DataGridView tableGrid;
        public EmployeeTable()
        {
            InitializeComponent();

            EmployeePanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Employees", "EmployeeID ASC");
            EmployeePanel.Controls.Add(tableGrid);

            PlaceHolderHelper.AttachPlaceHolder(SearchItemTextBox, "Enter id or name");

            // Context menu
            GridHelpers.AttachCopyIdContextMenu(tableGrid, "EmployeeID");
        }

        private void EmployeePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(EmployeePanel, new CreateEmployee());
        }
    }
}
