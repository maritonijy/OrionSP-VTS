using Vulcanizing_Shop.RootFolder;

namespace Vulcanizing_Shop
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Text = "Orion-SP | Sign in";
            AppTheme.StylePrimaryButton(LoginButon);
            AppTheme.StyleSecondaryButton(ClearButton);
            LoginButon.Text = "Sign in";
        }

        private void UsernameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // stop beep + stop AcceptButton
                PasswordTextBox.Focus();
            }
        }

        private void UsernameTextBox_Enter(object sender, EventArgs e)
        {
            this.AcceptButton = null; // disable login on Enter
        }

        private void PasswordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login_Click(sender, e);

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void PasswordTextBox_Enter(object sender, EventArgs e)
        {
            this.AcceptButton = LoginButon; // enable login again
        }

        private async void Login_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(UsernameTextBox.Text) &&
                !string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                if (UsernameTextBox.Text == "Admin" &&
                    PasswordTextBox.Text == "Password123")
                {
                    this.Hide();

                    HomeForm homeForm = new HomeForm();

                    homeForm.FormClosed += (s, args) =>
                    {
                        Application.Exit();
                    };

                    homeForm.Show();
                }
                else
                {
                    // 🔊 play error sound
                    System.Media.SystemSounds.Hand.Play();

                    // small delay para sabay sa popup
                    await Task.Delay(80);

                    MessageBox.Show("Invalid username or password.");
                }
            }
            else
            {
                // 🔊 play warning sound
                System.Media.SystemSounds.Exclamation.Play();

                await Task.Delay(80);

                MessageBox.Show("Please enter both username and password");
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                UsernameTextBox.Focus();
                UsernameTextBox.SelectionStart = UsernameTextBox.Text.Length;
            }));
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            this.Activate();
            UsernameTextBox.Focus();
            UsernameTextBox.Select();
        }

        public void ClearLoginFields()
        {
            UsernameTextBox.Clear();
            PasswordTextBox.Clear();
        }

        public void ResetLogin()
        {
            UsernameTextBox.Clear();
            PasswordTextBox.Clear();

            UsernameTextBox.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UsernameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearHelper.ClearText(UsernameTextBox, PasswordTextBox);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }
    }
}

