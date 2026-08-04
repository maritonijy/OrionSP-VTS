using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation.Text;
using System.Windows.Forms;
using Vulcanizing_Shop.RootFolder;

namespace Vulcanizing_Shop.SupplierFolder
{
    public partial class CreateSupplier : UserControl
    {
        public CreateSupplier()
        {
            InitializeComponent();
        }

        private void CreateSupplier_Load(object sender, EventArgs e)
        {

        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            string CompanyName = TextCompanyName.Text.Trim();
            string Location = TextLocation.Text.Trim();
            string ContactPerson = TextContactPerson.Text.Trim();
            string ContactNumber = TextContactNumber.Text.Trim();
            string Email = TextEmail.Text.Trim();

            //Inserting table

            string query = "INSERT INTO Supplier (CompanyName, Location, ContactPerson, ContactNumber, Email) Values (@CompanyName, @Location, @ContactPerson, @ContactNumber, @Email)";

            using (SqlConnection conn = new SqlConnection(DbConfig.connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompanyName", CompanyName);
                cmd.Parameters.AddWithValue("@Location", Location);
                cmd.Parameters.AddWithValue("@ContactPerson", ContactPerson);
                cmd.Parameters.AddWithValue("@ContactNumber", ContactNumber);
                cmd.Parameters.AddWithValue("@Email", Email);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // 3. Confirm success
            MessageBox.Show("Item created successfully!");

            // Clear field after saving
            TextCompanyName.Clear();
            TextLocation.Clear();
            TextContactPerson.Clear();
            TextEmail.Clear();
            TextContactNumber.Clear();
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearHelper.ClearText(TextCompanyName, TextLocation, TextContactPerson, TextEmail, TextContactNumber);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
