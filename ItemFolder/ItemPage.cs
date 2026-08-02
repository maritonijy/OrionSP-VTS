using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Vulcanizing_Shop.ItemFolder;
using Vulcanizing_Shop.RootFolder;
using static Vulcanizing_Shop.RootFolder.GridHelpers;
using static Vulcanizing_Shop.RootFolder.PageLoader;



namespace Vulcanizing_Shop
{
    public partial class ItemPage : UserControl
    {
        private DataGridView tableGrid;

        public ItemPage()
        {


            InitializeComponent();

            ItemPanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Items", "Id ASC");
            ItemPanel.Controls.Add(tableGrid);
           

            //Load all items immediately


            PlaceHolderHelper.AttachPlaceHolder(SearchItemTextBox, "Enter id or name");

            // Context menu
            GridHelpers.AttachCopyIdContextMenu(tableGrid, "Id");
        }
        private void ItemPage_Load(object sender, EventArgs e)
        {

        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(ItemPanel, new CreateItem());
        }

        private void DataGridViewItem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void EditButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(ItemPanel, new EditItem());
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {

            string keyword = SearchItemTextBox.Text.Trim();


            if (string.IsNullOrWhiteSpace(keyword))
            {
                tableGrid.DataSource = DatabaseHelper.GetTable("Items", "Id ASC");

            }
            else
            {
                DataTable results = DatabaseHelper.SearchItems(keyword);
                tableGrid.DataSource = results;
            }

        }

        private void RadioButtonASC_CheckedChanged(object sender, EventArgs e)
        {
            ItemPanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Items", "Id ASC");
            ItemPanel.Controls.Add(tableGrid);

            //Add this line
            tableGrid.DataSource = DatabaseHelper.GetTable("Items", "Id ASC");
        }

        private void RadioButtonDESC_CheckedChanged(object sender, EventArgs e)
        {
            ItemPanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Items", "Id DESC");
            ItemPanel.Controls.Add(tableGrid);

            // Add this line
            tableGrid.DataSource = DatabaseHelper.GetTable("Items", "Id DESC");
        }


        private void SearchItemTextBox_TextChanged(object sender, EventArgs e)
        {
            string keyword = SearchItemTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(SearchItemTextBox.Text) || SearchItemTextBox.Text == "Enter id or name")
            {
                // Reload all rows when empty

                tableGrid.DataSource = DatabaseHelper.GetTable("Items", "Id ASC");
            }
            else
            {
                // Filter by ID or ItemName
                tableGrid.DataSource = DatabaseHelper.SearchItems(keyword);
            }

        }


        private void DeleteButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(ItemPanel, new DeleteItem());
        }

        private void ItemPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GridContextMenu_Opening(object sender, CancelEventArgs e)
        {

        }

        private void copyIDToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }
    }

}
