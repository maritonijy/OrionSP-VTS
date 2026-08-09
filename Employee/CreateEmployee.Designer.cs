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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateEmployee));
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
            ButtonChoosePhoto = new Button();
            PictureBoxMain = new PictureBox();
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
            label6.Location = new Point(642, 116);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(394, 50);
            label6.TabIndex = 49;
            label6.Text = "ADD NEW EMPLOYEE";
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top;
            ClearButton.Location = new Point(866, 649);
            ClearButton.Margin = new Padding(2);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(68, 27);
            ClearButton.TabIndex = 48;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            // 
            // SaveButton
            // 
            SaveButton.Anchor = AnchorStyles.Top;
            SaveButton.Location = new Point(741, 649);
            SaveButton.Margin = new Padding(2);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(68, 27);
            SaveButton.TabIndex = 47;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // TextLastName
            // 
            TextLastName.Anchor = AnchorStyles.Top;
            TextLastName.BackColor = Color.Snow;
            TextLastName.Location = new Point(757, 395);
            TextLastName.Margin = new Padding(2);
            TextLastName.Name = "TextLastName";
            TextLastName.Size = new Size(194, 27);
            TextLastName.TabIndex = 44;
            // 
            // ContactPerson
            // 
            ContactPerson.Anchor = AnchorStyles.Top;
            ContactPerson.AutoSize = true;
            ContactPerson.BackColor = Color.Transparent;
            ContactPerson.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ContactPerson.Location = new Point(656, 395);
            ContactPerson.Margin = new Padding(2, 0, 2, 0);
            ContactPerson.Name = "ContactPerson";
            ContactPerson.Size = new Size(88, 20);
            ContactPerson.TabIndex = 43;
            ContactPerson.Text = "Last Name:";
            // 
            // TextFirstName
            // 
            TextFirstName.Anchor = AnchorStyles.Top;
            TextFirstName.BackColor = Color.Snow;
            TextFirstName.Location = new Point(757, 333);
            TextFirstName.Margin = new Padding(2);
            TextFirstName.Name = "TextFirstName";
            TextFirstName.Size = new Size(194, 27);
            TextFirstName.TabIndex = 42;
            TextFirstName.TextChanged += TextLocation_TextChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(654, 333);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 41;
            label2.Text = "First Name:";
            // 
            // TextName
            // 
            TextName.Anchor = AnchorStyles.Top;
            TextName.BackColor = Color.Snow;
            TextName.Location = new Point(757, 265);
            TextName.Margin = new Padding(2);
            TextName.Name = "TextName";
            TextName.Size = new Size(194, 27);
            TextName.TabIndex = 40;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(687, 265);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 39;
            label1.Text = "Name:";
            // 
            // TextEmployeeID
            // 
            TextEmployeeID.Anchor = AnchorStyles.Top;
            TextEmployeeID.BackColor = Color.Snow;
            TextEmployeeID.Location = new Point(757, 206);
            TextEmployeeID.Margin = new Padding(2);
            TextEmployeeID.Name = "TextEmployeeID";
            TextEmployeeID.Size = new Size(194, 27);
            TextEmployeeID.TabIndex = 52;
            TextEmployeeID.TextChanged += TextEmployeeID_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(642, 206);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(101, 20);
            label4.TabIndex = 51;
            label4.Text = "Employee ID:";
            // 
            // ButtonChoosePhoto
            // 
            ButtonChoosePhoto.Anchor = AnchorStyles.Top;
            ButtonChoosePhoto.Location = new Point(771, 598);
            ButtonChoosePhoto.Margin = new Padding(2);
            ButtonChoosePhoto.Name = "ButtonChoosePhoto";
            ButtonChoosePhoto.Size = new Size(136, 27);
            ButtonChoosePhoto.TabIndex = 54;
            ButtonChoosePhoto.Text = "Choose Photo";
            ButtonChoosePhoto.UseVisualStyleBackColor = true;
            ButtonChoosePhoto.Click += ButtonChoosePhoto_Click_1;
            // 
            // PictureBoxMain
            // 
            PictureBoxMain.ErrorImage = null;
            PictureBoxMain.InitialImage = null;
            PictureBoxMain.Location = new Point(771, 444);
            PictureBoxMain.Margin = new Padding(2);
            PictureBoxMain.Name = "PictureBoxMain";
            PictureBoxMain.Size = new Size(150, 150);
            PictureBoxMain.TabIndex = 55;
            PictureBoxMain.TabStop = false;
            PictureBoxMain.Click += PictureBoxMain_Click_1;
            // 
            // CreateEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            Controls.Add(PictureBoxMain);
            Controls.Add(ButtonChoosePhoto);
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
            DoubleBuffered = true;
            Margin = new Padding(2);
            MinimumSize = new Size(200, 200);
            Name = "CreateEmployee";
            Size = new Size(1902, 1033);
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
        private Button ButtonChoosePhoto;
        private PictureBox PictureBoxMain;
    }
}
