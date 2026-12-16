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

namespace Vulcanizing_Shop.Labor
{
    public partial class LaborPage : UserControl
    {
        private DataGridView tableGrid;

        public LaborPage()
        {
            InitializeComponent();
            AppTheme.StylePage(this);
            LaborPanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Labor", "Id ASC");
            LaborPanel.Controls.Add(tableGrid);
            GridHelpers.AttachCopyIdContextMenu(tableGrid, "Id");
            PlaceHolderHelper.AttachPlaceHolder(SearchItemTextBox, "Enter id or name");
            SearchButton.Click += SearchButton_Click;
            SearchItemTextBox.TextChanged += SearchItemTextBox_TextChanged;
            RadioButtonASC.CheckedChanged += Sort_CheckedChanged;
            radioButton2.CheckedChanged += Sort_CheckedChanged;
            RadioButtonASC.Checked = true;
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
            string orderBy = radioButton2.Checked ? "Id DESC" : "Id ASC";
            tableGrid.DataSource = string.IsNullOrWhiteSpace(keyword) || keyword == "Enter id or name"
                ? DatabaseHelper.GetTable("Labor", orderBy)
                : DatabaseHelper.SearchTable("Labor", "Id", keyword, orderBy);
        }
    }
}
