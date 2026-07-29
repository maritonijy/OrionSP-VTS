using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.RootFolder;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vulcanizing_Shop
{

    public partial class CreateItem : UserControl
    {


        public CreateItem()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            string ItemName = TextItemName.Text.Trim();
            string Category = TextCategory.Text.Trim();
            string BrandName = TextBrandName.Text.Trim();
            decimal UnitCost;
            string Unit = TextUnit.Text.Trim();


            if (!decimal.TryParse(TextUnitCost.Text, out UnitCost))
            {
                MessageBox.Show("Please enter a valid number for Unit Cost.");
                return;
            }

            //Inserting table

            string query = "INSERT INTO Items (ItemName, Category, BrandName, UnitCost, Unit) Values (@ItemName, @Category, @BrandName, @UnitCost, @Unit)";

            using (SqlConnection conn = new SqlConnection(DbConfig.connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ItemName", ItemName);
                cmd.Parameters.AddWithValue("@Category", Category);
                cmd.Parameters.AddWithValue("@BrandName", BrandName);
                cmd.Parameters.AddWithValue("@UnitCost", UnitCost);
                cmd.Parameters.AddWithValue("@Unit", Unit);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // 3. Confirm success
            MessageBox.Show("Item created successfully!");

            // Clear field after saving
            TextItemName.Clear();
            TextCategory.Clear();
            TextBrandName.Clear();
            TextUnitCost.Clear();
            TextUnit.Clear();

        }


        private void CreateItem_Load(object sender, EventArgs e)
        {

        }

        private void TextUnitCost_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextUnit_TextChanged(object sender, EventArgs e)
        {

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearHelper.ClearText(TextItemName, TextBrandName, TextCategory, TextUnit, TextUnitCost);
        }
    }
}
