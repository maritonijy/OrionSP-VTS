using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.RootFolder;

namespace Vulcanizing_Shop.ItemFolder
{
    public partial class DeleteItem : UserControl
    {

        public DeleteItem()
        {
            InitializeComponent();

            DeleteButton.Click += (s, e) =>
            {
                // Confirmation first
                if (MessageBox.Show("Are you sure you want to delete this record?",
                                    "Confirm Delete",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning) == DialogResult.No)
                {
                    return;
                }

            };

            // Wire up the helper to Delete button
            EditFormHelper.AttachDelete(
                DeleteButton,   //delete button on the panel
                TextBoxID,      //ID textbox
                "Items",        //table name
                "Id"            //ID column name
            );

        }

        private void TextBoxID_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(TextBoxID.Text.Trim(), out int id))
            {
                DataRow row = DatabaseHelper.GetRowById("Items", "Id", id);
                if (row != null)
                {
                    TextItemName.Text = row["ItemName"].ToString();
                    TextCategory.Text = row["Category"].ToString();
                    TextBrandName.Text = row["BrandName"].ToString();
                    TextUnitCost.Text = Convert.ToDecimal(row["UnitCost"]).ToString("0.00");
                    TextUnit.Text = row["Unit"].ToString();

                    //  Move focus to ItemName
                    TextItemName.Focus();
                }
                else
                {
                    MessageBox.Show("Item not found.");
                }

            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {


        }

        private void DeleteItem_Load(object sender, EventArgs e)
        {

        }

        private void TextUnitCost_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextUnit_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearHelper.ClearText(TextItemName, TextCategory, TextBrandName, TextUnitCost, TextUnit);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
