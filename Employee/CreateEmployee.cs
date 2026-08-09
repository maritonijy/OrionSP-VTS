using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.RootFolder;

namespace Vulcanizing_Shop.Employee
{
    public partial class CreateEmployee : UserControl
    {
        private byte[] photoBytes;
        public CreateEmployee()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.SuspendLayout();
            this.ResumeLayout(false);
        }

        private void CreateEmployee_Load(object sender, EventArgs e)
        {

        }



        private void SaveButton_Click(object sender, EventArgs e)
        {

            // Collect form data
            int EmployeeID = int.Parse(TextEmployeeID.Text);
            string Name = TextName.Text;
            string FirstName = TextFirstName.Text;
            string LastName = TextLastName.Text;

            byte[] Picture = photoBytes;

            // Let user pick a photo


            // Insert into database
            string connString = DbConfig.connectionString;
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("INSERT INTO Employees (EmployeeID, Name, FirstName, LastName, Picture) VALUES (@EmployeeID, @Name, @FirstName, @LastName, @Picture)", conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                cmd.Parameters.AddWithValue("@Name", Name);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Picture", (object)Picture ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Employee created successfully!");
        }

        private void TextLocation_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButtonChoosePhoto_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Preview in PictureBox
                    PictureBoxMain.SizeMode = PictureBoxSizeMode.Zoom;
                    PictureBoxMain.Image = Image.FromFile(ofd.FileName);

                    // Convert to byte[]
                    photoBytes = File.ReadAllBytes(ofd.FileName);
                }
            }
        }

        private void TextEmployeeID_TextChanged(object sender, EventArgs e)
        {

        }

        private void PictureBoxMain_Click(object sender, EventArgs e)
        {
     
        }

        private void PictureBoxMain_Click_1(object sender, EventArgs e)
        {

        }
    }
}

