namespace Vulcanizing_Shop.SupplierFolder
{
    partial class SupplierPage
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
            TopPanel = new Panel();
            radioButton2 = new RadioButton();
            EditButton = new Button();
            DeleteButton = new Button();
            CreateButton = new Button();
            SearchItemTextBox = new TextBox();
            SearchButton = new Button();
            RadioButtonASC = new RadioButton();
            SupplierPanel = new Panel();
            contextMenuStrip1 = new ContextMenuStrip(components);
            copySupplierIDToolStripMenuItem = new ToolStripMenuItem();
            TopPanel.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.Controls.Add(radioButton2);
            TopPanel.Controls.Add(EditButton);
            TopPanel.Controls.Add(DeleteButton);
            TopPanel.Controls.Add(CreateButton);
            TopPanel.Controls.Add(SearchItemTextBox);
            TopPanel.Controls.Add(SearchButton);
            TopPanel.Controls.Add(RadioButtonASC);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(1470, 114);
            TopPanel.TabIndex = 0;
            TopPanel.Paint += TopPanel_Paint;
            // 
            // radioButton2
            // 
            radioButton2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(1269, 70);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(80, 29);
            radioButton2.TabIndex = 6;
            radioButton2.TabStop = true;
            radioButton2.Text = "DESC";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // EditButton
            // 
            EditButton.BackColor = Color.Maroon;
            EditButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditButton.ForeColor = SystemColors.ControlLightLight;
            EditButton.Location = new Point(280, 20);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(146, 52);
            EditButton.TabIndex = 8;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = false;
            EditButton.Click += EditButton_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.Maroon;
            DeleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = SystemColors.ControlLightLight;
            DeleteButton.Location = new Point(505, 20);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(146, 52);
            DeleteButton.TabIndex = 9;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // CreateButton
            // 
            CreateButton.BackColor = Color.Maroon;
            CreateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreateButton.ForeColor = SystemColors.ControlLightLight;
            CreateButton.Location = new Point(53, 20);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(146, 52);
            CreateButton.TabIndex = 7;
            CreateButton.Text = "Create";
            CreateButton.UseVisualStyleBackColor = false;
            CreateButton.Click += CreateButton_Click;
            // 
            // SearchItemTextBox
            // 
            SearchItemTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchItemTextBox.ForeColor = SystemColors.InactiveCaption;
            SearchItemTextBox.Location = new Point(922, 32);
            SearchItemTextBox.Name = "SearchItemTextBox";
            SearchItemTextBox.Size = new Size(238, 31);
            SearchItemTextBox.TabIndex = 11;
            // 
            // SearchButton
            // 
            SearchButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchButton.Location = new Point(775, 29);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(112, 34);
            SearchButton.TabIndex = 10;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = true;
            // 
            // RadioButtonASC
            // 
            RadioButtonASC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            RadioButtonASC.AutoSize = true;
            RadioButtonASC.Location = new Point(1269, 20);
            RadioButtonASC.Name = "RadioButtonASC";
            RadioButtonASC.Size = new Size(70, 29);
            RadioButtonASC.TabIndex = 12;
            RadioButtonASC.TabStop = true;
            RadioButtonASC.Text = "ASC";
            RadioButtonASC.UseVisualStyleBackColor = true;
            // 
            // SupplierPanel
            // 
            SupplierPanel.Dock = DockStyle.Fill;
            SupplierPanel.Location = new Point(0, 114);
            SupplierPanel.Name = "SupplierPanel";
            SupplierPanel.Size = new Size(1470, 644);
            SupplierPanel.TabIndex = 1;
            SupplierPanel.Paint += SupplierPanel_Paint_1;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { copySupplierIDToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(150, 36);
            // 
            // copySupplierIDToolStripMenuItem
            // 
            copySupplierIDToolStripMenuItem.Name = "copySupplierIDToolStripMenuItem";
            copySupplierIDToolStripMenuItem.Size = new Size(149, 32);
            copySupplierIDToolStripMenuItem.Text = "Copy ID";
            copySupplierIDToolStripMenuItem.Click += copySupplierIDToolStripMenuItem_Click;
            // 
            // SupplierPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(SupplierPanel);
            Controls.Add(TopPanel);
            Name = "SupplierPage";
            Size = new Size(1470, 758);
            Load += SupplierPanel_Load;
            TopPanel.ResumeLayout(false);
            TopPanel.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel TopPanel;
        private RadioButton radioButton2;
        private Button EditButton;
        private Button DeleteButton;
        private Button CreateButton;
        private TextBox SearchItemTextBox;
        private Button SearchButton;
        private RadioButton RadioButtonASC;
        private Panel SupplierPanel;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem copySupplierIDToolStripMenuItem;
    }
}
