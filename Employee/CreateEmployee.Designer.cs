namespace Vulcanizing_Shop.Employee
{
    partial class CreateEmployee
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
            label6 = new Label();
            ClearButton = new Button();
            SaveButton = new Button();
            TextLastName = new TextBox();
            ContactPerson = new Label();
            TextFirstName = new TextBox();
            label2 = new Label();
            TextName = new TextBox();
            label1 = new Label();
            TextEmployeeID = new TextBox();
            label4 = new Label();
            PictureBoxMain = new PictureBox();
            ButtonChoosePhoto = new Button();
            ((System.ComponentModel.ISupportInitialize)PictureBoxMain).BeginInit();
            SuspendLayout();
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(568, 90);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(480, 61);
            label6.TabIndex = 49;
            label6.Text = "ADD NEW EMPLOYEE";
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top;
            ClearButton.Location = new Point(848, 688);
            ClearButton.Margin = new Padding(2);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(85, 30);
            ClearButton.TabIndex = 48;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            // 
            // SaveButton
            // 
            SaveButton.Anchor = AnchorStyles.Top;
            SaveButton.Location = new Point(691, 688);
            SaveButton.Margin = new Padding(2);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(85, 30);
            SaveButton.TabIndex = 47;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // TextLastName
            // 
            TextLastName.Anchor = AnchorStyles.Top;
            TextLastName.BackColor = Color.Snow;
            TextLastName.Location = new Point(711, 439);
            TextLastName.Margin = new Padding(2);
            TextLastName.Name = "TextLastName";
            TextLastName.Size = new Size(242, 31);
            TextLastName.TabIndex = 44;
            // 
            // ContactPerson
            // 
            ContactPerson.Anchor = AnchorStyles.Top;
            ContactPerson.AutoSize = true;
            ContactPerson.BackColor = Color.Transparent;
            ContactPerson.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ContactPerson.Location = new Point(585, 439);
            ContactPerson.Margin = new Padding(2, 0, 2, 0);
            ContactPerson.Name = "ContactPerson";
            ContactPerson.Size = new Size(101, 25);
            ContactPerson.TabIndex = 43;
            ContactPerson.Text = "Last Name";
            // 
            // TextFirstName
            // 
            TextFirstName.Anchor = AnchorStyles.Top;
            TextFirstName.BackColor = Color.Snow;
            TextFirstName.Location = new Point(711, 361);
            TextFirstName.Margin = new Padding(2);
            TextFirstName.Name = "TextFirstName";
            TextFirstName.Size = new Size(242, 31);
            TextFirstName.TabIndex = 42;
            TextFirstName.TextChanged += TextLocation_TextChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(583, 361);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 41;
            label2.Text = "First Name";
            // 
            // TextName
            // 
            TextName.Anchor = AnchorStyles.Top;
            TextName.BackColor = Color.Snow;
            TextName.Location = new Point(711, 276);
            TextName.Margin = new Padding(2);
            TextName.Name = "TextName";
            TextName.Size = new Size(242, 31);
            TextName.TabIndex = 40;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(624, 276);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(62, 25);
            label1.TabIndex = 39;
            label1.Text = "Name";
            // 
            // TextEmployeeID
            // 
            TextEmployeeID.Anchor = AnchorStyles.Top;
            TextEmployeeID.BackColor = Color.Snow;
            TextEmployeeID.Location = new Point(711, 203);
            TextEmployeeID.Margin = new Padding(2);
            TextEmployeeID.Name = "TextEmployeeID";
            TextEmployeeID.Size = new Size(242, 31);
            TextEmployeeID.TabIndex = 52;
            TextEmployeeID.TextChanged += TextEmployeeID_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(567, 203);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(119, 25);
            label4.TabIndex = 51;
            label4.Text = "Employee ID";
            // 
            // PictureBoxMain
            // 
            PictureBoxMain.Location = new Point(752, 572);
            PictureBoxMain.Name = "PictureBoxMain";
            PictureBoxMain.Size = new Size(117, 85);
            PictureBoxMain.TabIndex = 53;
            PictureBoxMain.TabStop = false;
            // 
            // ButtonChoosePhoto
            // 
            ButtonChoosePhoto.Anchor = AnchorStyles.Top;
            ButtonChoosePhoto.Location = new Point(725, 522);
            ButtonChoosePhoto.Name = "ButtonChoosePhoto";
            ButtonChoosePhoto.Size = new Size(170, 34);
            ButtonChoosePhoto.TabIndex = 54;
            ButtonChoosePhoto.Text = "Choose Photo";
            ButtonChoosePhoto.UseVisualStyleBackColor = true;
            ButtonChoosePhoto.Click += ButtonChoosePhoto_Click_1;
            // 
            // CreateEmployee
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ButtonChoosePhoto);
            Controls.Add(PictureBoxMain);
            Controls.Add(TextEmployeeID);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(ClearButton);
            Controls.Add(SaveButton);
            Controls.Add(TextLastName);
            Controls.Add(ContactPerson);
            Controls.Add(TextFirstName);
            Controls.Add(label2);
            Controls.Add(TextName);
            Controls.Add(label1);
            Name = "CreateEmployee";
            Size = new Size(1507, 977);
            Load += CreateEmployee_Load;
            ((System.ComponentModel.ISupportInitialize)PictureBoxMain).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private Button ClearButton;
        private Button SaveButton;
        private TextBox TextLastName;
        private Label ContactPerson;
        private TextBox TextFirstName;
        private Label label2;
        private TextBox TextName;
        private Label label1;
        private TextBox TextEmployeeID;
        private Label label4;
        private PictureBox PictureBoxMain;
        private Button ButtonChoosePhoto;
    }
}
