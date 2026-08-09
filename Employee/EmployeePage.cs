using Microsoft.Data.SqlClient;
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

namespace Vulcanizing_Shop.Employee
{
    public partial class EmployeePage : UserControl
    {
        public EmployeePage()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.BackgroundImage = Properties.Resources.bg4;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            EnableDoubleBuffer(CenterPanel);


            textBoxEmpID1.ReadOnly = true;
            textBoxName1.ReadOnly = true;
            textBoxEmpID2.ReadOnly = true;
            textBoxName2.ReadOnly = true;
            textBoxEmpID3.ReadOnly = true;
            textBoxName3.ReadOnly = true;
            textBoxEmpID4.ReadOnly = true;
            textBoxName4.ReadOnly = true;
            textBoxEmpID5.ReadOnly = true;
            textBoxName5.ReadOnly = true;

            string connString = DbConfig.connectionString;

            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("SELECT TOP 6 EmployeeID, Name, Picture FROM Employees ORDER BY EmployeeID", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    int index = 0;
                    while (reader.Read() && index != 4)
                    {
                        int empId = (int)reader["EmployeeID"];
                        string empName = reader["Name"].ToString();

                        Image img = null;

                        if (reader["Picture"] != DBNull.Value)
                        {
                            byte[] imgBytes = (byte[])reader["Picture"];

                            using (var ms = new MemoryStream(imgBytes))
                            using (var tempImage = Image.FromStream(ms))
                            {
                                img = new Bitmap(tempImage);
                            }
                        }

                        switch (index)
                        {
                            case 0:
                                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                                pictureBox1.Image = img;
                                textBoxEmpID1.Text = empId.ToString();
                                textBoxName1.Text = empName;
                                break;
                            case 1:
                                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                                pictureBox2.Image = img;
                                textBoxEmpID2.Text = empId.ToString();
                                textBoxName2.Text = empName;
                                break;
                            case 2:
                                pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
                                pictureBox3.Image = img;
                                textBoxEmpID3.Text = empId.ToString();
                                textBoxName3.Text = empName;
                                break;
                            case 3:
                                pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
                                pictureBox4.Image = img;
                                textBoxEmpID4.Text = empId.ToString();
                                textBoxName4.Text = empName;
                                break;
                            case 4:
                                pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
                                pictureBox5.Image = img;
                                textBoxEmpID5.Text = empId.ToString();
                                textBoxName5.Text = empName;
                                break;


                        }

                        index++;
                    }

                }

            }



        }

        private void EmployeePage_Load(object sender, EventArgs e)
        {
            CenterPanel.BackgroundImage = Properties.Resources.bg4;
            CenterPanel.BackgroundImageLayout = ImageLayout.Stretch;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(CenterPanel, new EmployeeTable());
        }

        private void CenterPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxEmpID1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxName1_TextChanged(object sender, EventArgs e)
        {

        }

        private void DeleteButton1_Click(object sender, EventArgs e)
        {
            // Confirm first
            if (MessageBox.Show("Are you sure you want to delete this employee?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
            {
                return; // user cancelled
            }

            // Validate EmployeeID
            if (!int.TryParse(textBoxEmpID1.Text.Trim(), out int employeeId))
            {
                MessageBox.Show("Invalid Employee ID.");
                return;
            }

            string connString = DbConfig.connectionString;
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeID = @EmployeeID", conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                MessageBox.Show(rows > 0
                    ? "Employee deleted successfully!"
                    : "No employee found with that ID.");
            }
        }

        private void DeleteButton2_Click(object sender, EventArgs e)
        {
            // Confirm first
            if (MessageBox.Show("Are you sure you want to delete this employee?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
            {
                return; // user cancelled
            }

            // Validate EmployeeID
            if (!int.TryParse(textBoxEmpID2.Text.Trim(), out int employeeId))
            {
                MessageBox.Show("Invalid Employee ID.");
                return;
            }

            string connString = DbConfig.connectionString;
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeID = @EmployeeID", conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                MessageBox.Show(rows > 0
                    ? "Employee deleted successfully!"
                    : "No employee found with that ID.");
            }
        }

        private void DeleteButton3_Click(object sender, EventArgs e)
        {
            // Confirm first
            if (MessageBox.Show("Are you sure you want to delete this employee?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
            {
                return; // user cancelled
            }

            // Validate EmployeeID
            if (!int.TryParse(textBoxEmpID3.Text.Trim(), out int employeeId))
            {
                MessageBox.Show("Invalid Employee ID.");
                return;
            }

            string connString = DbConfig.connectionString;
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeID = @EmployeeID", conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                MessageBox.Show(rows > 0
                    ? "Employee deleted successfully!"
                    : "No employee found with that ID.");
            }
        }

        private void DeleteButton4_Click(object sender, EventArgs e)
        {
            // Confirm first
            if (MessageBox.Show("Are you sure you want to delete this employee?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
            {
                return; // user cancelled
            }

            // Validate EmployeeID
            if (!int.TryParse(textBoxEmpID4.Text.Trim(), out int employeeId))
            {
                MessageBox.Show("Invalid Employee ID.");
                return;
            }

            string connString = DbConfig.connectionString;
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeID = @EmployeeID", conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                MessageBox.Show(rows > 0
                    ? "Employee deleted successfully!"
                    : "No employee found with that ID.");
            }
        }

        private void DeleteButton5_Click(object sender, EventArgs e)
        {
            // Confirm first
            if (MessageBox.Show("Are you sure you want to delete this employee?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
            {
                return; // user cancelled
            }

            // Validate EmployeeID
            if (!int.TryParse(textBoxEmpID5.Text.Trim(), out int employeeId))
            {
                MessageBox.Show("Invalid Employee ID.");
                return;
            }

            string connString = DbConfig.connectionString;
            using (var conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeID = @EmployeeID", conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                MessageBox.Show(rows > 0
                    ? "Employee deleted successfully!"
                    : "No employee found with that ID.");
            }
        }
        private void EnableDoubleBuffer(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                .SetValue(control, true, null);
        }
    }
}

