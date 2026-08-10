using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.AdvancesFolder;
using Vulcanizing_Shop.Employee;
using Vulcanizing_Shop.Labor;
using Vulcanizing_Shop.RootFolder;
using Vulcanizing_Shop.SupplierFolder;

namespace Vulcanizing_Shop
{
    public partial class HomeForm : Form

    {
        private System.Media.SystemSound clickSound = System.Media.SystemSounds.Asterisk;

        private Button activeButton;
        public HomeForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void ItemButton_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(MainPanel, new ItemPage());

            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            PageLoader.LoadPage(MainPanel, new SupplierPage());

            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button8_Click(object sender, EventArgs e)
        {

            // Reset the previously active button
            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            // Highlight the new active button
            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button13_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            PageLoader.LoadPage(MainPanel, new EmployeePage());

            if (activeButton != null)
                activeButton.BackColor = SystemColors.Control;

            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private async void Logout_btn_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Beep.Play();
            await Task.Delay(80);

            if (MessageBox.Show("Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                MainForm loginForm = Application.OpenForms
                    .OfType<MainForm>()
                    .FirstOrDefault();

                if (loginForm != null)
                {
                    this.Hide();
                    loginForm.Show();
                    loginForm.ResetLogin();
                }
            }
        }

        private void button6_Click_1(object sender, EventArgs e)
        {

            PageLoader.LoadPage(MainPanel, new AdvancedPage());

            //Active Color 
            if (activeButton != null)

                activeButton.BackColor = SystemColors.Control;

            activeButton = (Button)sender;
            activeButton.BackColor = Color.LightBlue;

        }

        private void MainPanel_click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            PageLoader.LoadPage(MainPanel, new LaborPage());
        }
    }
}
