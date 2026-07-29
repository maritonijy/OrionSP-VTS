namespace Vulcanizing_Shop.ItemFolder
{
    partial class EditItem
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
            ClearButton = new Button();
            SaveButton = new Button();
            TextUnitCost = new TextBox();
            label4 = new Label();
            TextBrandName = new TextBox();
            label3 = new Label();
            TextCategory = new TextBox();
            label2 = new Label();
            TextItemName = new TextBox();
            label1 = new Label();
            label5 = new Label();
            TextBoxID = new TextBox();
            label6 = new Label();
            TextUnit = new TextBox();
            Unit = new Label();
            SuspendLayout();
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top;
            ClearButton.Location = new Point(725, 808);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(132, 46);
            ClearButton.TabIndex = 19;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.Anchor = AnchorStyles.Top;
            SaveButton.Location = new Point(480, 808);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(132, 46);
            SaveButton.TabIndex = 18;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // TextUnitCost
            // 
            TextUnitCost.Anchor = AnchorStyles.Top;
            TextUnitCost.BackColor = Color.Snow;
            TextUnitCost.Location = new Point(480, 706);
            TextUnitCost.Name = "TextUnitCost";
            TextUnitCost.Size = new Size(377, 31);
            TextUnitCost.TabIndex = 17;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(349, 709);
            label4.Name = "label4";
            label4.Size = new Size(90, 25);
            label4.TabIndex = 16;
            label4.Text = "Unit Cost";
            // 
            // TextBrandName
            // 
            TextBrandName.Anchor = AnchorStyles.Top;
            TextBrandName.BackColor = Color.Snow;
            TextBrandName.Location = new Point(480, 512);
            TextBrandName.Name = "TextBrandName";
            TextBrandName.Size = new Size(377, 31);
            TextBrandName.TabIndex = 15;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(349, 515);
            label3.Name = "label3";
            label3.Size = new Size(113, 25);
            label3.TabIndex = 14;
            label3.Text = "BrandName";
            // 
            // TextCategory
            // 
            TextCategory.Anchor = AnchorStyles.Top;
            TextCategory.BackColor = Color.Snow;
            TextCategory.Location = new Point(480, 422);
            TextCategory.Name = "TextCategory";
            TextCategory.Size = new Size(377, 31);
            TextCategory.TabIndex = 13;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(349, 425);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 12;
            label2.Text = "Category";
            // 
            // TextItemName
            // 
            TextItemName.Anchor = AnchorStyles.Top;
            TextItemName.BackColor = Color.Snow;
            TextItemName.Location = new Point(480, 327);
            TextItemName.Name = "TextItemName";
            TextItemName.Size = new Size(377, 31);
            TextItemName.TabIndex = 11;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(349, 327);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 10;
            label1.Text = "Item Name";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(348, 236);
            label5.Name = "label5";
            label5.Size = new Size(114, 25);
            label5.TabIndex = 20;
            label5.Text = "Enter the ID";
            // 
            // TextBoxID
            // 
            TextBoxID.Anchor = AnchorStyles.Top;
            TextBoxID.BackColor = Color.Snow;
            TextBoxID.Location = new Point(480, 236);
            TextBoxID.Name = "TextBoxID";
            TextBoxID.Size = new Size(377, 31);
            TextBoxID.TabIndex = 21;
            TextBoxID.TextChanged += TextBoxID_TextChanged;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 22F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(560, 105);
            label6.Name = "label6";
            label6.Size = new Size(195, 60);
            label6.TabIndex = 22;
            label6.Text = "Edit row";
            // 
            // TextUnit
            // 
            TextUnit.Anchor = AnchorStyles.Top;
            TextUnit.BackColor = Color.Snow;
            TextUnit.Location = new Point(480, 606);
            TextUnit.Name = "TextUnit";
            TextUnit.Size = new Size(377, 31);
            TextUnit.TabIndex = 24;
            TextUnit.TextChanged += TextUnit_TextChanged;
            // 
            // Unit
            // 
            Unit.Anchor = AnchorStyles.Top;
            Unit.AutoSize = true;
            Unit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Unit.Location = new Point(349, 609);
            Unit.Name = "Unit";
            Unit.Size = new Size(113, 25);
            Unit.TabIndex = 23;
            Unit.Text = "BrandName";
            // 
            // EditItem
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
            Controls.Add(SaveButton);
            Controls.Add(TextUnitCost);
            Controls.Add(label4);
            Controls.Add(TextBrandName);
            Controls.Add(label3);
            Controls.Add(TextCategory);
            Controls.Add(label2);
            Controls.Add(TextItemName);
            Controls.Add(label1);
            Name = "EditItem";
            Size = new Size(1244, 917);
            Load += EditItem_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ClearButton;
        private Button SaveButton;
        private TextBox TextUnitCost;
        private Label label4;
        private TextBox TextBrandName;
        private Label label3;
        private TextBox TextCategory;
        private Label label2;
        private TextBox TextItemName;
        private Label label1;
        private Label label5;
        private TextBox TextBoxID;
        private Label label6;
        private TextBox TextUnit;
        private Label Unit;
    }
}
