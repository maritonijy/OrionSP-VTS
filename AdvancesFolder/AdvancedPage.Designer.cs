namespace Vulcanizing_Shop.AdvancesFolder
{
    partial class AdvancedPage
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
            radioButton2 = new RadioButton();
            EditButton = new Button();
            DeleteButton = new Button();
            CreateButton = new Button();
            SearchItemTextBox = new TextBox();
            SearchButton = new Button();
            RadioButtonASC = new RadioButton();
            panel1 = new Panel();
            AdvancedPanel = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // radioButton2
            // 
            radioButton2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(1264, 75);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(80, 29);
            radioButton2.TabIndex = 13;
            radioButton2.TabStop = true;
            radioButton2.Text = "DESC";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // EditButton
            // 
            EditButton.BackColor = Color.Maroon;
            EditButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditButton.ForeColor = SystemColors.ControlLightLight;
            EditButton.Location = new Point(275, 25);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(146, 52);
            EditButton.TabIndex = 15;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = false;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.Maroon;
            DeleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = SystemColors.ControlLightLight;
            DeleteButton.Location = new Point(499, 25);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(146, 52);
            DeleteButton.TabIndex = 16;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = false;
            // 
            // CreateButton
            // 
            CreateButton.BackColor = Color.Maroon;
            CreateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreateButton.ForeColor = SystemColors.ControlLightLight;
            CreateButton.Location = new Point(51, 25);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(146, 52);
            CreateButton.TabIndex = 14;
            CreateButton.Text = "Create";
            CreateButton.UseVisualStyleBackColor = false;
            CreateButton.Click += CreateButton_Click;
            // 
            // SearchItemTextBox
            // 
            SearchItemTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchItemTextBox.ForeColor = SystemColors.InactiveCaption;
            SearchItemTextBox.Location = new Point(917, 37);
            SearchItemTextBox.Name = "SearchItemTextBox";
            SearchItemTextBox.Size = new Size(238, 31);
            SearchItemTextBox.TabIndex = 18;
            // 
            // SearchButton
            // 
            SearchButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchButton.Location = new Point(770, 34);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(112, 34);
            SearchButton.TabIndex = 17;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = true;
            // 
            // RadioButtonASC
            // 
            RadioButtonASC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            RadioButtonASC.AutoSize = true;
            RadioButtonASC.Location = new Point(1264, 25);
            RadioButtonASC.Name = "RadioButtonASC";
            RadioButtonASC.Size = new Size(70, 29);
            RadioButtonASC.TabIndex = 19;
            RadioButtonASC.TabStop = true;
            RadioButtonASC.Text = "ASC";
            RadioButtonASC.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(CreateButton);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(RadioButtonASC);
            panel1.Controls.Add(EditButton);
            panel1.Controls.Add(SearchButton);
            panel1.Controls.Add(DeleteButton);
            panel1.Controls.Add(SearchItemTextBox);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1383, 114);
            panel1.TabIndex = 20;
            // 
            // AdvancedPanel
            // 
            AdvancedPanel.Dock = DockStyle.Fill;
            AdvancedPanel.Location = new Point(0, 114);
            AdvancedPanel.Name = "AdvancedPanel";
            AdvancedPanel.Size = new Size(1383, 675);
            AdvancedPanel.TabIndex = 21;
            AdvancedPanel.Paint += AdvancedPanel_Paint;
            // 
            // AdvancedPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(AdvancedPanel);
            Controls.Add(panel1);
            Name = "AdvancedPage";
            Size = new Size(1383, 789);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton radioButton2;
        private Button EditButton;
        private Button DeleteButton;
        private Button CreateButton;
        private TextBox SearchItemTextBox;
        private Button SearchButton;
        private RadioButton RadioButtonASC;
        private Panel panel1;
        private Panel AdvancedPanel;
    }
}
