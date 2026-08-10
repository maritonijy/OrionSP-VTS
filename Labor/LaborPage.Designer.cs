namespace Vulcanizing_Shop.Labor
{
    partial class LaborPage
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
            MenuPanel = new Panel();
            LaborPanel = new Panel();
            radioButton2 = new RadioButton();
            DeleteButton = new Button();
            SearchItemTextBox = new TextBox();
            RadioButtonASC = new RadioButton();
            EditButton = new Button();
            SearchButton = new Button();
            CreateButton = new Button();
            MenuPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MenuPanel
            // 
            MenuPanel.Controls.Add(radioButton2);
            MenuPanel.Controls.Add(DeleteButton);
            MenuPanel.Controls.Add(CreateButton);
            MenuPanel.Controls.Add(SearchItemTextBox);
            MenuPanel.Controls.Add(SearchButton);
            MenuPanel.Controls.Add(RadioButtonASC);
            MenuPanel.Controls.Add(EditButton);
            MenuPanel.Dock = DockStyle.Top;
            MenuPanel.Location = new Point(0, 0);
            MenuPanel.Name = "MenuPanel";
            MenuPanel.Size = new Size(1637, 115);
            MenuPanel.TabIndex = 0;
            // 
            // LaborPanel
            // 
            LaborPanel.Dock = DockStyle.Fill;
            LaborPanel.Location = new Point(0, 115);
            LaborPanel.Name = "LaborPanel";
            LaborPanel.Size = new Size(1637, 745);
            LaborPanel.TabIndex = 1;
            // 
            // radioButton2
            // 
            radioButton2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(1311, 70);
            radioButton2.Margin = new Padding(2);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(80, 29);
            radioButton2.TabIndex = 6;
            radioButton2.TabStop = true;
            radioButton2.Text = "DESC";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.Maroon;
            DeleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = SystemColors.ControlLightLight;
            DeleteButton.Location = new Point(547, 20);
            DeleteButton.Margin = new Padding(2);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(146, 52);
            DeleteButton.TabIndex = 9;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = false;
            // 
            // SearchItemTextBox
            // 
            SearchItemTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchItemTextBox.ForeColor = SystemColors.InactiveCaption;
            SearchItemTextBox.Location = new Point(964, 31);
            SearchItemTextBox.Margin = new Padding(2);
            SearchItemTextBox.Name = "SearchItemTextBox";
            SearchItemTextBox.Size = new Size(238, 31);
            SearchItemTextBox.TabIndex = 11;
            // 
            // RadioButtonASC
            // 
            RadioButtonASC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            RadioButtonASC.AutoSize = true;
            RadioButtonASC.Location = new Point(1311, 20);
            RadioButtonASC.Margin = new Padding(2);
            RadioButtonASC.Name = "RadioButtonASC";
            RadioButtonASC.Size = new Size(70, 29);
            RadioButtonASC.TabIndex = 12;
            RadioButtonASC.TabStop = true;
            RadioButtonASC.Text = "ASC";
            RadioButtonASC.UseVisualStyleBackColor = true;
            // 
            // EditButton
            // 
            EditButton.BackColor = Color.Maroon;
            EditButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EditButton.ForeColor = SystemColors.ControlLightLight;
            EditButton.Location = new Point(321, 20);
            EditButton.Margin = new Padding(2);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(146, 52);
            EditButton.TabIndex = 8;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = false;
            // 
            // SearchButton
            // 
            SearchButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchButton.Location = new Point(817, 29);
            SearchButton.Margin = new Padding(2);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(112, 34);
            SearchButton.TabIndex = 10;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = true;
            // 
            // CreateButton
            // 
            CreateButton.BackColor = Color.Maroon;
            CreateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreateButton.ForeColor = SystemColors.ControlLightLight;
            CreateButton.Location = new Point(95, 20);
            CreateButton.Margin = new Padding(2);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(146, 52);
            CreateButton.TabIndex = 7;
            CreateButton.Text = "Create";
            CreateButton.UseVisualStyleBackColor = false;
            // 
            // LaborPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(LaborPanel);
            Controls.Add(MenuPanel);
            Name = "LaborPage";
            Size = new Size(1637, 860);
            MenuPanel.ResumeLayout(false);
            MenuPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel MenuPanel;
        private RadioButton radioButton2;
        private Button DeleteButton;
        private Button CreateButton;
        private TextBox SearchItemTextBox;
        private Button SearchButton;
        private RadioButton RadioButtonASC;
        private Button EditButton;
        private Panel LaborPanel;
    }
}
