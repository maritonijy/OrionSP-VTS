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
using static Vulcanizing_Shop.RootFolder.GridHelpers;

namespace Vulcanizing_Shop.AdvancesFolder
{
    public partial class AdvancedPage : UserControl
    {
        private DataGridView tableGrid;
        public AdvancedPage()
        {
            InitializeComponent();
            AppTheme.StylePage(this);


            AdvancedPanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Advances", "AdvanceID ASC");
            AdvancedPanel.Controls.Add(tableGrid);


            //Load all items immediately


            PlaceHolderHelper.AttachPlaceHolder(SearchItemTextBox, "Enter id or name");

            // Context menu
            GridHelpers.AttachCopyIdContextMenu(tableGrid, "AdvanceID");
            SearchButton.Click += SearchButton_Click;
            SearchItemTextBox.TextChanged += SearchItemTextBox_TextChanged;
            RadioButtonASC.CheckedChanged += Sort_CheckedChanged;
            radioButton2.CheckedChanged += Sort_CheckedChanged;
            RadioButtonASC.Checked = true;
        }

        private void AdvancedPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Advance creation is not configured yet. Use the existing records table to review entries.", "Coming soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string orderBy = radioButton2.Checked ? "AdvanceID DESC" : "AdvanceID ASC";
            tableGrid.DataSource = string.IsNullOrWhiteSpace(keyword) || keyword == "Enter id or name"
                ? DatabaseHelper.GetTable("Advances", orderBy)
                : DatabaseHelper.SearchTable("Advances", "AdvanceID", keyword, orderBy);
        }
    }
}
