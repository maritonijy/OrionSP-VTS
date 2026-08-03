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
    public partial class DeleteSupplier : UserControl
    {
        public DeleteSupplier()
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
                "Supplier",        //table name
                "SupplierID"            //ID column name
            );


        }

        private void DeleteSupplier_Load(object sender, EventArgs e)
        {

        }

        private void DeleteSupplier_Load_1(object sender, EventArgs e)
        {

        }

        private void TextBoxID_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(TextBoxID.Text.Trim(), out int id))
            {
                DataRow row = DatabaseHelper.GetRowById("Supplier", "SupplierID", id);
                if (row != null)
                {
                    TextCompanyName.Text = row["CompanyName"].ToString();
                    TextLocation.Text = row["Location"].ToString();
                    TextContactPerson.Text = row["ContactPerson"].ToString();
                    TextContactNumber.Text = row["ContactNumber"].ToString();
                    TextEmail.Text = row["Email"].ToString();

                    //  Move focus to ItemName
                    TextCompanyName.Focus();
                }
                else
                {
                    MessageBox.Show("Supplier not found.");
                }

            }
        }
    }
}
