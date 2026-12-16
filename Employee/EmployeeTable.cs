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
            AppTheme.StylePage(this);

            EmployeePanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Employees", "EmployeeID ASC");
            EmployeePanel.Controls.Add(tableGrid);

            PlaceHolderHelper.AttachPlaceHolder(SearchItemTextBox, "Enter id or name");

            // Context menu
            GridHelpers.AttachCopyIdContextMenu(tableGrid, "EmployeeID");
            SearchButton.Click += SearchButton_Click;
            SearchItemTextBox.TextChanged += SearchItemTextBox_TextChanged;
            RadioButtonASC.CheckedChanged += Sort_CheckedChanged;
            radioButton2.CheckedChanged += Sort_CheckedChanged;
            RadioButtonASC.Checked = true;
        }

        private void EmployeePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(EmployeePanel, new CreateEmployee());
        }

        private void SearchButton_Click(object? sender, EventArgs e) => RefreshGrid();

        private void SearchItemTextBox_TextChanged(object? sender, EventArgs e)
        {
            if (SearchItemTextBox.Text.Length == 0 || SearchItemTextBox.Text == "Enter id or name")
                RefreshGrid();
        }

        private void Sort_CheckedChanged(object? sender, EventArgs e)
        {
            if (((RadioButton)sender!).Checked)
                RefreshGrid();
        }

        private void RefreshGrid()
        {
            string keyword = SearchItemTextBox.Text.Trim();
            string orderBy = radioButton2.Checked ? "EmployeeID DESC" : "EmployeeID ASC";
            tableGrid.DataSource = string.IsNullOrWhiteSpace(keyword) || keyword == "Enter id or name"
                ? DatabaseHelper.GetTable("Employees", orderBy)
                : DatabaseHelper.SearchTable("Employees", "EmployeeID", keyword, orderBy, "Name", "FirstName", "LastName");
        }
    }
}
