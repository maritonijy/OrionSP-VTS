namespace Vulcanizing_Shop.Employee
{
    partial class EmployeeTable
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
            SearchItemTextBox = new TextBox();
            RadioButtonASC = new RadioButton();
            SearchButton = new Button();
            CreateButton = new Button();
            panel1 = new Panel();
            EmployeePanel = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // radioButton2
            // 
            radioButton2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(1258, 69);
            radioButton2.Margin = new Padding(2);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(80, 29);
            radioButton2.TabIndex = 6;
            radioButton2.TabStop = true;
            radioButton2.Text = "DESC";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // SearchItemTextBox
            // 
            SearchItemTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchItemTextBox.ForeColor = SystemColors.InactiveCaption;
            SearchItemTextBox.Location = new Point(911, 30);
            SearchItemTextBox.Margin = new Padding(2);
            SearchItemTextBox.Name = "SearchItemTextBox";
            SearchItemTextBox.Size = new Size(238, 31);
            SearchItemTextBox.TabIndex = 11;
            // 
            // RadioButtonASC
            // 
            RadioButtonASC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            RadioButtonASC.AutoSize = true;
            RadioButtonASC.Location = new Point(1258, 19);
            RadioButtonASC.Margin = new Padding(2);
            RadioButtonASC.Name = "RadioButtonASC";
            RadioButtonASC.Size = new Size(70, 29);
            RadioButtonASC.TabIndex = 12;
            RadioButtonASC.TabStop = true;
            RadioButtonASC.Text = "ASC";
            RadioButtonASC.UseVisualStyleBackColor = true;
            // 
            // SearchButton
            // 
            SearchButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SearchButton.Location = new Point(764, 28);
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
            CreateButton.Location = new Point(94, 19);
            CreateButton.Margin = new Padding(2);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(146, 52);
            CreateButton.TabIndex = 7;
            CreateButton.Text = "Create";
            CreateButton.UseVisualStyleBackColor = false;
            CreateButton.Click += CreateButton_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(CreateButton);
            panel1.Controls.Add(SearchButton);
            panel1.Controls.Add(SearchItemTextBox);
            panel1.Controls.Add(RadioButtonASC);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1443, 112);
            panel1.TabIndex = 13;
            // 
            // EmployeePanel
            // 
            EmployeePanel.Dock = DockStyle.Fill;
            EmployeePanel.Location = new Point(0, 112);
            EmployeePanel.Name = "EmployeePanel";
            EmployeePanel.Size = new Size(1443, 650);
            EmployeePanel.TabIndex = 14;
            EmployeePanel.Paint += EmployeePanel_Paint;
            // 
            // EmployeeTable
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(EmployeePanel);
            Controls.Add(panel1);
            Name = "EmployeeTable";
            Size = new Size(1443, 762);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton radioButton2;
        private TextBox SearchItemTextBox;
        private RadioButton RadioButtonASC;
        private Button SearchButton;
        private Button CreateButton;
        private Panel panel1;
        private Panel EmployeePanel;
    }
}
