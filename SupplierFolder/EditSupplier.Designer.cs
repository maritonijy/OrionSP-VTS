namespace Vulcanizing_Shop.SupplierFolder
{
    partial class EditSupplier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditSupplier));
            TextContactNumber = new TextBox();
            Unit = new Label();
            label6 = new Label();
            TextBoxID = new TextBox();
            label5 = new Label();
            ClearButton = new Button();
            SaveButton = new Button();
            TextEmail = new TextBox();
            label4 = new Label();
            TextContactPerson = new TextBox();
            label3 = new Label();
            TextLocation = new TextBox();
            label2 = new Label();
            TextCompanyName = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // TextContactNumber
            // 
            TextContactNumber.Anchor = AnchorStyles.Top;
            TextContactNumber.BackColor = Color.Snow;
            TextContactNumber.Location = new Point(485, 443);
            TextContactNumber.Margin = new Padding(2);
            TextContactNumber.Name = "TextContactNumber";
            TextContactNumber.Size = new Size(242, 27);
            TextContactNumber.TabIndex = 39;
            // 
            // Unit
            // 
            Unit.Anchor = AnchorStyles.Top;
            Unit.AutoSize = true;
            Unit.BackColor = Color.Transparent;
            Unit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Unit.Location = new Point(351, 443);
            Unit.Margin = new Padding(2, 0, 2, 0);
            Unit.Name = "Unit";
            Unit.Size = new Size(125, 20);
            Unit.TabIndex = 38;
            Unit.Text = "Contact Number";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(281, 114);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(529, 50);
            label6.TabIndex = 37;
            label6.Text = "EDIT SUPPLIER INFOMATION";
            // 
            // TextBoxID
            // 
            TextBoxID.Anchor = AnchorStyles.Top;
            TextBoxID.BackColor = Color.Snow;
            TextBoxID.Location = new Point(485, 207);
            TextBoxID.Margin = new Padding(2);
            TextBoxID.Name = "TextBoxID";
            TextBoxID.Size = new Size(242, 27);
            TextBoxID.TabIndex = 36;
            TextBoxID.TextChanged += TextBoxID_TextChanged;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(382, 207);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(93, 20);
            label5.TabIndex = 35;
            label5.Text = "Enter the ID";
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top;
            ClearButton.Location = new Point(642, 572);
            ClearButton.Margin = new Padding(2);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(85, 30);
            ClearButton.TabIndex = 34;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            // 
            // SaveButton
            // 
            SaveButton.Anchor = AnchorStyles.Top;
            SaveButton.Location = new Point(485, 572);
            SaveButton.Margin = new Padding(2);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(85, 30);
            SaveButton.TabIndex = 33;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            // 
            // TextEmail
            // 
            TextEmail.Anchor = AnchorStyles.Top;
            TextEmail.BackColor = Color.Snow;
            TextEmail.Location = new Point(485, 507);
            TextEmail.Margin = new Padding(2);
            TextEmail.Name = "TextEmail";
            TextEmail.Size = new Size(242, 27);
            TextEmail.TabIndex = 32;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(422, 507);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 31;
            label4.Text = "Email";
            // 
            // TextContactPerson
            // 
            TextContactPerson.Anchor = AnchorStyles.Top;
            TextContactPerson.BackColor = Color.Snow;
            TextContactPerson.Location = new Point(485, 383);
            TextContactPerson.Margin = new Padding(2);
            TextContactPerson.Name = "TextContactPerson";
            TextContactPerson.Size = new Size(242, 27);
            TextContactPerson.TabIndex = 30;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(355, 383);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(115, 20);
            label3.TabIndex = 29;
            label3.Text = "Contact Person";
            // 
            // TextLocation
            // 
            TextLocation.Anchor = AnchorStyles.Top;
            TextLocation.BackColor = Color.Snow;
            TextLocation.Location = new Point(485, 326);
            TextLocation.Margin = new Padding(2);
            TextLocation.Name = "TextLocation";
            TextLocation.Size = new Size(242, 27);
            TextLocation.TabIndex = 28;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(401, 327);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 27;
            label2.Text = "Location";
            // 
            // TextCompanyName
            // 
            TextCompanyName.Anchor = AnchorStyles.Top;
            TextCompanyName.BackColor = Color.Snow;
            TextCompanyName.Location = new Point(485, 265);
            TextCompanyName.Margin = new Padding(2);
            TextCompanyName.Name = "TextCompanyName";
            TextCompanyName.Size = new Size(242, 27);
            TextCompanyName.TabIndex = 26;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(355, 265);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(121, 20);
            label1.TabIndex = 25;
            label1.Text = "Company Name";
            // 
            // EditSupplier
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            Controls.Add(TextContactNumber);
            Controls.Add(Unit);
            Controls.Add(label6);
            Controls.Add(TextBoxID);
            Controls.Add(label5);
            Controls.Add(ClearButton);
            Controls.Add(SaveButton);
            Controls.Add(TextEmail);
            Controls.Add(label4);
            Controls.Add(TextContactPerson);
            Controls.Add(label3);
            Controls.Add(TextLocation);
            Controls.Add(label2);
            Controls.Add(TextCompanyName);
            Controls.Add(label1);
            DoubleBuffered = true;
            Margin = new Padding(2, 2, 2, 2);
            Name = "EditSupplier";
            Size = new Size(1087, 574);
            Load += EditSupplier_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextContactNumber;
        private Label Unit;
        private Label label6;
        private TextBox TextBoxID;
        private Label label5;
        private Button ClearButton;
        private Button SaveButton;
        private TextBox TextEmail;
        private Label label4;
        private TextBox TextContactPerson;
        private Label label3;
        private TextBox TextLocation;
        private Label label2;
        private TextBox TextCompanyName;
        private Label label1;
    }
}
