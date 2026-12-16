using System.Data;
using System.Drawing;
using System.Linq;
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
        private Button? activeButton;

        public HomeForm()
        {
            InitializeComponent();
            ConfigureShell();
            ShowDashboard();
        }

        private void ConfigureShell()
        {
            Text = "Orion-SP | Vulcanizing Shop";
            BackColor = AppTheme.PageBackground;
            MinimumSize = new Size(1100, 700);
            panel1.BackColor = AppTheme.Sidebar;
            panel1.Padding = new Padding(18, 14, 18, 14);

            var brand = new Panel { Dock = DockStyle.Top, Height = 94, BackColor = AppTheme.Sidebar };
            brand.Controls.Add(new Label { AutoSize = true, Text = "ORION-SP", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 17F), Location = new Point(6, 4) });
            brand.Controls.Add(new Label { AutoSize = true, Text = "VULCANIZING SHOP", ForeColor = AppTheme.Accent, Font = new Font("Segoe UI Semibold", 8F), Location = new Point(8, 42) });
            brand.Controls.Add(new Label { AutoSize = true, Text = "Operations workspace", ForeColor = Color.FromArgb(190, 170, 175), Font = new Font("Segoe UI", 8F), Location = new Point(8, 64) });

            var navigation = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = AppTheme.Sidebar,
                Padding = new Padding(0, 8, 0, 8)
            };

            RemoveDesignerNavigationHandlers();
            AddNavigationButton(navigation, button13, "Dashboard", ShowDashboard);
            AddNavigationButton(navigation, ItemButton, "Inventory", () => ShowPage(new ItemPage(), ItemButton));
            AddNavigationButton(navigation, button3, "Employees", () => ShowPage(new EmployeePage(), button3));
            AddNavigationButton(navigation, LaborButton, "Labor", () => ShowPage(new LaborPage(), LaborButton));
            AddNavigationButton(navigation, button6, "Advances", () => ShowPage(new AdvancedPage(), button6));
            AddNavigationButton(navigation, SupplierButton, "Suppliers", () => ShowPage(new SupplierPage(), SupplierButton));

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = AppTheme.Sidebar };
            Logout_btn.Parent = footer;
            Logout_btn.Dock = DockStyle.Fill;
            Logout_btn.Margin = new Padding(0);
            Logout_btn.Text = "Sign out";
            Logout_btn.BackColor = Color.FromArgb(71, 34, 43);
            Logout_btn.ForeColor = Color.White;
            Logout_btn.FlatStyle = FlatStyle.Flat;
            Logout_btn.FlatAppearance.BorderSize = 0;
            Logout_btn.Font = new Font("Segoe UI Semibold", 9.5F);

            panel1.Controls.Clear();
            panel1.Controls.Add(navigation);
            panel1.Controls.Add(footer);
            panel1.Controls.Add(brand);
        }

        private void RemoveDesignerNavigationHandlers()
        {
            button13.Click -= button13_Click_1;
            ItemButton.Click -= ItemButton_Click;
            button3.Click -= button3_Click_1;
            LaborButton.Click -= button2_Click_1;
            button6.Click -= button6_Click_1;
            SupplierButton.Click -= button7_Click;
        }

        private static void AddNavigationButton(FlowLayoutPanel navigation, Button button, string text, Action action)
        {
            button.Text = text;
            AppTheme.StyleNavigationButton(button);
            button.Click += (_, _) => action();
            navigation.Controls.Add(button);
        }

        private void ShowPage(UserControl page, Button button)
        {
            PageLoader.LoadPage(MainPanel, page);
            SetActiveButton(button);
        }

        private void SetActiveButton(Button button)
        {
            if (activeButton != null)
                AppTheme.StyleNavigationButton(activeButton);

            activeButton = button;
            AppTheme.StyleNavigationButton(activeButton, true);
        }

        private void ShowDashboard()
        {
            SetActiveButton(button13);
            MainPanel.Controls.Clear();
            MainPanel.BackColor = AppTheme.PageBackground;

            var content = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.PageBackground, Padding = new Padding(32, 24, 32, 28) };
            var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = AppTheme.PageBackground };
            header.Controls.Add(new Label { AutoSize = true, Text = "Good day, Admin", ForeColor = AppTheme.Text, Font = new Font("Segoe UI Semibold", 23F), Location = new Point(0, 0) });
            header.Controls.Add(new Label { AutoSize = true, Text = "Here’s a quick view of your shop operations.", ForeColor = AppTheme.MutedText, Font = new Font("Segoe UI", 10F), Location = new Point(2, 44) });
            header.Controls.Add(new Label { AutoSize = false, Width = 260, Dock = DockStyle.Right, TextAlign = ContentAlignment.TopRight, Text = DateTime.Now.ToString("dddd, MMMM d, yyyy"), ForeColor = AppTheme.MutedText, Font = new Font("Segoe UI Semibold", 9F), Padding = new Padding(0, 14, 0, 0) });

            var cards = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 142, BackColor = AppTheme.PageBackground, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Padding = new Padding(0, 0, 0, 12) };
            cards.Controls.Add(new DashboardCard("Inventory", Count("Items"), "Items tracked", AppTheme.Primary));
            cards.Controls.Add(new DashboardCard("Employees", Count("Employees"), "Team members", Color.FromArgb(63, 112, 137)));
            cards.Controls.Add(new DashboardCard("Suppliers", Count("Supplier"), "Active partners", Color.FromArgb(52, 128, 91)));
            cards.Controls.Add(new DashboardCard("Advances", Count("Advances"), "Recorded entries", AppTheme.Accent));

            var section = new Label { Dock = DockStyle.Top, Height = 38, Text = "QUICK ACTIONS", ForeColor = AppTheme.MutedText, Font = new Font("Segoe UI Semibold", 9F), Padding = new Padding(0, 12, 0, 0) };
            var activityGrid = CreateActivityGrid();
            var quickActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, FlowDirection = FlowDirection.LeftToRight, BackColor = AppTheme.PageBackground };
            quickActions.Controls.Add(CreateQuickAction("Open inventory", () => ShowPage(new ItemPage(), ItemButton)));
            quickActions.Controls.Add(CreateQuickAction("View employees", () => ShowPage(new EmployeePage(), button3)));
            quickActions.Controls.Add(CreateQuickAction("Review advances", () => ShowPage(new AdvancedPage(), button6)));

            content.Controls.Add(activityGrid);
            content.Controls.Add(section);
            content.Controls.Add(quickActions);
            content.Controls.Add(cards);
            content.Controls.Add(header);
            MainPanel.Controls.Add(content);
        }

        private static string Count(string tableName)
        {
            return DatabaseHelper.TryGetCount(tableName)?.ToString("N0") ?? "—";
        }

        private static DataGridView CreateActivityGrid()
        {
            var table = new DataTable();
            table.Columns.Add("Area");
            table.Columns.Add("Status");
            table.Columns.Add("Next step");
            table.Rows.Add("Inventory", "Ready", "Review stock levels and unit costs");
            table.Rows.Add("Employees", "Ready", "Manage employee profiles and records");
            table.Rows.Add("Suppliers", "Ready", "Keep supplier contacts up to date");
            table.Rows.Add("Advances", "Ready", "Review recorded employee advances");

            var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = table };
            AppTheme.StyleGrid(grid);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            return grid;
        }

        private static Button CreateQuickAction(string text, Action action, int width = 155)
        {
            var button = new Button { Text = text, Width = width, Height = 38, Margin = new Padding(0, 0, 10, 0) };
            AppTheme.StylePrimaryButton(button);
            button.Click += (_, _) => action();
            return button;
        }

        private async void Logout_btn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Sign out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            await System.Threading.Tasks.Task.Delay(80);
            MainForm? loginForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
            if (loginForm != null)
            {
                Hide();
                loginForm.Show();
                loginForm.ResetLogin();
            }
        }

        private void HomeForm_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void panel5_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void MainPanel_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click_1(object sender, EventArgs e) { }
        private void ItemButton_Click(object? sender, EventArgs e) { }
        private void button7_Click(object? sender, EventArgs e) { }
        private void button13_Click(object sender, EventArgs e) { }
        private void button11_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button10_Click(object sender, EventArgs e) { }
        private void button12_Click(object sender, EventArgs e) { }
        private void button8_Click(object sender, EventArgs e) { }
        private void button13_Click_1(object? sender, EventArgs e) { }
        private void button3_Click_1(object? sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button6_Click_1(object? sender, EventArgs e) { }
        private void MainPanel_click(object sender, EventArgs e) { }
        private void button2_Click_1(object? sender, EventArgs e) { }
    }
}
