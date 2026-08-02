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

namespace Vulcanizing_Shop.SupplierFolder
{
    public partial class EditSupplier : UserControl
    {
        public EditSupplier()
        {
            InitializeComponent();

            var mappings = new Dictionary<string, System.Windows.Forms.TextBox>
        {
            { "CompanyName", TextCompanyName },
            { "Location", TextLocation },
            { "ContactPerson", TextContactPerson },
            { "ContactNumber", TextContactNumber },
            { "Email", TextEmail}
        };

            EditFormHelper.AutoFillFields(TextBoxID, "Supplier", "SupplierID", mappings);
            EditFormHelper.AttachSave(SaveButton, TextBoxID, "Supplier", "SupplierID", mappings);
        }

        private void EditSupplier_Load(object sender, EventArgs e)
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
                    

                    // Move focus to Company name
                    TextCompanyName.Focus();
                }
                else
                {
                    MessageBox.Show("Item not found.");
                }

            }
        }
    }
}
