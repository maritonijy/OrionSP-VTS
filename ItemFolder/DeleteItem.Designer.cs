namespace Vulcanizing_Shop.ItemFolder
{
    partial class DeleteItem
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
            TextBoxID = new TextBox();
            label5 = new Label();
            ClearButton = new Button();
            DeleteButton = new Button();
            TextUnitCost = new TextBox();
            label4 = new Label();
            TextBrandName = new TextBox();
            label3 = new Label();
            TextCategory = new TextBox();
            label2 = new Label();
            TextItemName = new TextBox();
            label1 = new Label();
            TextUnit = new TextBox();
            Unit = new Label();
            SuspendLayout();
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 22F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(579, 91);
            label6.Name = "label6";
            label6.Size = new Size(258, 60);
            label6.TabIndex = 35;
            label6.Text = "Delete Row";
            // 
            // TextBoxID
            // 
            TextBoxID.Anchor = AnchorStyles.Top;
            TextBoxID.BackColor = Color.Snow;
            TextBoxID.Location = new Point(579, 231);
            TextBoxID.Name = "TextBoxID";
            TextBoxID.Size = new Size(377, 31);
            TextBoxID.TabIndex = 34;
            TextBoxID.TextChanged += TextBoxID_TextChanged;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(447, 231);
            label5.Name = "label5";
            label5.Size = new Size(114, 25);
            label5.TabIndex = 33;
            label5.Text = "Enter the ID";
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top;
            ClearButton.Location = new Point(824, 821);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(132, 46);
            ClearButton.TabIndex = 32;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += button1_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.Anchor = AnchorStyles.Top;
            DeleteButton.Location = new Point(579, 821);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(132, 46);
            DeleteButton.TabIndex = 31;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += SaveButton_Click;
            // 
            // TextUnitCost
            // 
            TextUnitCost.Anchor = AnchorStyles.Top;
            TextUnitCost.BackColor = Color.Snow;
            TextUnitCost.Location = new Point(579, 705);
            TextUnitCost.Name = "TextUnitCost";
            TextUnitCost.Size = new Size(377, 31);
            TextUnitCost.TabIndex = 30;
            TextUnitCost.TextChanged += TextUnitCost_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(447, 708);
            label4.Name = "label4";
            label4.Size = new Size(90, 25);
            label4.TabIndex = 29;
            label4.Text = "Unit Cost";
            // 
            // TextBrandName
            // 
            TextBrandName.Anchor = AnchorStyles.Top;
            TextBrandName.BackColor = Color.Snow;
            TextBrandName.Location = new Point(579, 507);
            TextBrandName.Name = "TextBrandName";
            TextBrandName.Size = new Size(377, 31);
            TextBrandName.TabIndex = 28;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(448, 510);
            label3.Name = "label3";
            label3.Size = new Size(113, 25);
            label3.TabIndex = 27;
            label3.Text = "BrandName";
            // 
            // TextCategory
            // 
            TextCategory.Anchor = AnchorStyles.Top;
            TextCategory.BackColor = Color.Snow;
            TextCategory.Location = new Point(579, 417);
            TextCategory.Name = "TextCategory";
            TextCategory.Size = new Size(377, 31);
            TextCategory.TabIndex = 26;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(448, 420);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 25;
            label2.Text = "Category";
            // 
            // TextItemName
            // 
            TextItemName.Anchor = AnchorStyles.Top;
            TextItemName.BackColor = Color.Snow;
            TextItemName.Location = new Point(579, 322);
            TextItemName.Name = "TextItemName";
            TextItemName.Size = new Size(377, 31);
            TextItemName.TabIndex = 24;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(448, 322);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 23;
            label1.Text = "Item Name";
            // 
            // TextUnit
            // 
            TextUnit.Anchor = AnchorStyles.Top;
            TextUnit.BackColor = Color.Snow;
            TextUnit.Location = new Point(579, 608);
            TextUnit.Name = "TextUnit";
            TextUnit.Size = new Size(377, 31);
            TextUnit.TabIndex = 37;
            TextUnit.TextChanged += TextUnit_TextChanged;
            // 
            // Unit
            // 
            Unit.Anchor = AnchorStyles.Top;
            Unit.AutoSize = true;
            Unit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Unit.Location = new Point(447, 608);
            Unit.Name = "Unit";
            Unit.Size = new Size(48, 25);
            Unit.TabIndex = 36;
            Unit.Text = "Unit";
            // 
            // DeleteItem
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LemonChiffon;
            Controls.Add(TextUnit);
            Controls.Add(Unit);
            Controls.Add(label6);
            Controls.Add(TextBoxID);
            Controls.Add(label5);
            Controls.Add(ClearButton);
            Controls.Add(DeleteButton);
            Controls.Add(TextUnitCost);
            Controls.Add(label4);
            Controls.Add(TextBrandName);
            Controls.Add(label3);
            Controls.Add(TextCategory);
            Controls.Add(label2);
            Controls.Add(TextItemName);
            Controls.Add(label1);
            Name = "DeleteItem";
            Size = new Size(1402, 925);
            Load += DeleteItem_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private TextBox TextBoxID;
        private Label label5;
        private Button ClearButton;
        private Button DeleteButton;
        private TextBox TextUnitCost;
        private Label label4;
        private TextBox TextBrandName;
        private Label label3;
        private TextBox TextCategory;
        private Label label2;
        private TextBox TextItemName;
        private Label label1;
        private TextBox TextUnit;
        private Label Unit;
    }
}
