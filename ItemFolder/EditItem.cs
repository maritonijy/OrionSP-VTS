using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vulcanizing_Shop.ItemFolder
{
    public partial class EditItem : UserControl
    {
        public EditItem()
        {
            InitializeComponent();

           

            var mappings = new Dictionary<string, System.Windows.Forms.TextBox>
        {
            { "ItemName", TextItemName },
            { "Category", TextCategory },
            { "BrandName", TextBrandName },
            { "UnitCost", TextUnitCost },
            { "Unit", TextUnit}
        };

            EditFormHelper.AutoFillFields(TextBoxID, "Items", "Id", mappings);
            EditFormHelper.AttachSave(SaveButton, TextBoxID, "Items", "Id", mappings);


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

                    // Move focus to ItemName
                    TextItemName.Focus();
                }
                else
                {
                    MessageBox.Show("Item not found.");
                }

            }

        }



        private void EditItem_Load(object sender, EventArgs e)
        {

        }

        private void SaveButton_Click(object sender, EventArgs e)
        {


        }

        private void TextUnit_TextChanged(object sender, EventArgs e)
        {

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearHelper.ClearText(TextItemName, TextCategory, TextBrandName, TextUnitCost, TextUnit);
        }
    }
}
