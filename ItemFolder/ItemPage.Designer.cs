namespace Vulcanizing_Shop
{
    partial class ItemPage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel3 = new Panel();
            radioButton2 = new RadioButton();
            DeleteButton = new Button();
            SearchItemTextBox = new TextBox();
            RadioButtonASC = new RadioButton();
            EditButton = new Button();
            SearchButton = new Button();
            CreateButton = new Button();
            ItemPanel = new Panel();
            GridContextMenu = new ContextMenuStrip(components);
            copyIDToolStripMenuItem = new ToolStripMenuItem();
            panel3.SuspendLayout();
            GridContextMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.Controls.Add(radioButton2);
            panel3.Controls.Add(DeleteButton);
            panel3.Controls.Add(SearchItemTextBox);
            panel3.Controls.Add(RadioButtonASC);
            panel3.Controls.Add(EditButton);
            panel3.Controls.Add(SearchButton);
            panel3.Controls.Add(CreateButton);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Margin = new Padding(2);
            panel3.Name = "panel3";
            panel3.Size = new Size(1472, 112);
            panel3.TabIndex = 0;
            panel3.Paint += panel3_Paint;
            // 
            // radioButton2
            // 
            radioButton2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(1282, 71);
            radioButton2.Margin = new Padding(2);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(80, 29);
            radioButton2.TabIndex = 0;
            radioButton2.TabStop = true;
            radioButton2.Text = "DESC";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += RadioButtonDESC_CheckedChanged;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.Maroon;
            DeleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = SystemColors.ControlLightLight;
            DeleteButton.Location = new Point(518, 21);
            DeleteButton.Margin = new Padding(2);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(146, 52);
            DeleteButton.TabIndex = 2;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // SearchItemTextBox
            // 
            SearchItemTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchItemTextBox.ForeColor = SystemColors.InactiveCaption;
            SearchItemTextBox.Location = new Point(935, 32);
            SearchItemTextBox.Margin = new Padding(2);
            SearchItemTextBox.Name = "SearchItemTextBox";
            SearchItemTextBox.Size = new Size(238, 31);
            SearchItemTextBox.TabIndex = 4;
            SearchItemTextBox.TextChanged += SearchItemTextBox_TextChanged;
            // 
            // RadioButtonASC
            // 
            RadioButtonASC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            RadioButtonASC.AutoSize = true;
            RadioButtonASC.Location = new Point(1282, 21);
            RadioButtonASC.Margin = new Padding(2);
            RadioButtonASC.Name = "RadioButtonASC";
            RadioButtonASC.Size = new Size(70, 29);
            RadioButtonASC.TabIndex = 5;
            RadioButtonASC.TabStop = true;
            RadioButtonASC.Text = "ASC";
            RadioButtonASC.UseVisualStyleBackColor = true;
            RadioButtonASC.CheckedChanged += RadioButtonASC_CheckedChanged;
            // 
            // EditButton
            // 
            EditButton.BackColor = Color.Maroon;
            EditButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditButton.ForeColor = SystemColors.ControlLightLight;
            EditButton.Location = new Point(292, 21);
            EditButton.Margin = new Padding(2);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(146, 52);
            EditButton.TabIndex = 1;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = false;
            EditButton.Click += EditButton_Click;
            // 
            // SearchButton
            // 
            SearchButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchButton.Location = new Point(788, 30);
            SearchButton.Margin = new Padding(2);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(112, 34);
            SearchButton.TabIndex = 3;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = true;
            SearchButton.Click += SearchButton_Click;
            // 
            // CreateButton
            // 
            CreateButton.BackColor = Color.Maroon;
            CreateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreateButton.ForeColor = SystemColors.ControlLightLight;
            CreateButton.Location = new Point(66, 21);
            CreateButton.Margin = new Padding(2);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(146, 52);
            CreateButton.TabIndex = 0;
            CreateButton.Text = "Create";
            CreateButton.UseVisualStyleBackColor = false;
            CreateButton.Click += CreateButton_Click;
            // 
            // ItemPanel
            // 
            ItemPanel.BackgroundImageLayout = ImageLayout.Stretch;
            ItemPanel.Dock = DockStyle.Fill;
            ItemPanel.Location = new Point(0, 112);
            ItemPanel.Margin = new Padding(2);
            ItemPanel.Name = "ItemPanel";
            ItemPanel.Size = new Size(1472, 606);
            ItemPanel.TabIndex = 1;
            ItemPanel.Paint += ItemPanel_Paint;
            // 
            // GridContextMenu
            // 
            GridContextMenu.ImageScalingSize = new Size(24, 24);
            GridContextMenu.Items.AddRange(new ToolStripItem[] { copyIDToolStripMenuItem });
            GridContextMenu.Name = "GridContextMenu";
            GridContextMenu.Size = new Size(241, 69);
            GridContextMenu.Opening += GridContextMenu_Opening;
            // 
            // copyIDToolStripMenuItem
            // 
            copyIDToolStripMenuItem.Name = "copyIDToolStripMenuItem";
            copyIDToolStripMenuItem.Size = new Size(240, 32);
            copyIDToolStripMenuItem.Text = "Copy ID";
            copyIDToolStripMenuItem.Click += copyIDToolStripMenuItem_Click;
            // 
            // ItemPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(ItemPanel);
            Controls.Add(panel3);
            Margin = new Padding(2);
            Name = "ItemPage";
            Size = new Size(1472, 718);
            Load += ItemPage_Load;
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            GridContextMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button SearchButton;
        private Button Create;
        private Panel panel2;
        private Panel panel3;
        private Button CreateButton;
        private Panel CreateItemPanel;
        private Panel ItemPanel;
        private Button DeleteButton;
        private Button EditButton;
        private ContextMenuStrip GridContextMenu;
        private ToolStripMenuItem copyIDToolStripMenuItem;
        private TextBox SearchItemTextBox;
        private RadioButton radioButton2;
        private RadioButton RadioButtonASC;
        private Panel panel1;
    }
}
