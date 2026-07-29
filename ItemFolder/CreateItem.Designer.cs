namespace Vulcanizing_Shop
{
    partial class CreateItem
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
            label1 = new Label();
            TextItemName = new TextBox();
            TextCategory = new TextBox();
            label2 = new Label();
            TextBrandName = new TextBox();
            label3 = new Label();
            TextUnitCost = new TextBox();
            label4 = new Label();
            SaveButton = new Button();
            ClearButton = new Button();
            label6 = new Label();
            TextUnit = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(285, 212);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 0;
            label1.Text = "Item Name";
            // 
            // TextItemName
            // 
            TextItemName.Anchor = AnchorStyles.Top;
            TextItemName.BackColor = Color.Snow;
            TextItemName.Location = new Point(416, 212);
            TextItemName.Name = "TextItemName";
            TextItemName.Size = new Size(377, 31);
            TextItemName.TabIndex = 1;
            // 
            // TextCategory
            // 
            TextCategory.Anchor = AnchorStyles.Top;
            TextCategory.BackColor = Color.Snow;
            TextCategory.Location = new Point(416, 307);
            TextCategory.Name = "TextCategory";
            TextCategory.Size = new Size(377, 31);
            TextCategory.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(285, 310);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 2;
            label2.Text = "Category";
            // 
            // TextBrandName
            // 
            TextBrandName.Anchor = AnchorStyles.Top;
            TextBrandName.BackColor = Color.Snow;
            TextBrandName.Location = new Point(416, 397);
            TextBrandName.Name = "TextBrandName";
            TextBrandName.Size = new Size(377, 31);
            TextBrandName.TabIndex = 5;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(285, 400);
            label3.Name = "label3";
            label3.Size = new Size(113, 25);
            label3.TabIndex = 4;
            label3.Text = "BrandName";
            // 
            // TextUnitCost
            // 
            TextUnitCost.Anchor = AnchorStyles.Top;
            TextUnitCost.BackColor = Color.Snow;
            TextUnitCost.Location = new Point(416, 595);
            TextUnitCost.Name = "TextUnitCost";
            TextUnitCost.Size = new Size(377, 31);
            TextUnitCost.TabIndex = 7;
            TextUnitCost.TextChanged += TextUnitCost_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(285, 598);
            label4.Name = "label4";
            label4.Size = new Size(90, 25);
            label4.TabIndex = 6;
            label4.Text = "Unit Cost";
            // 
            // SaveButton
            // 
            SaveButton.Anchor = AnchorStyles.Top;
            SaveButton.Location = new Point(416, 736);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(132, 46);
            SaveButton.TabIndex = 8;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top;
            ClearButton.Location = new Point(661, 736);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(132, 46);
            ClearButton.TabIndex = 9;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 22F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(390, 105);
            label6.Name = "label6";
            label6.Size = new Size(346, 60);
            label6.TabIndex = 23;
            label6.Text = "Create new row";
            // 
            // TextUnit
            // 
            TextUnit.Anchor = AnchorStyles.Top;
            TextUnit.BackColor = Color.Snow;
            TextUnit.Location = new Point(416, 495);
            TextUnit.Name = "TextUnit";
            TextUnit.Size = new Size(377, 31);
            TextUnit.TabIndex = 25;
            TextUnit.TextChanged += TextUnit_TextChanged;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(285, 498);
            label5.Name = "label5";
            label5.Size = new Size(48, 25);
            label5.TabIndex = 24;
            label5.Text = "Unit";
            // 
            // CreateItem
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LemonChiffon;
            Controls.Add(TextUnit);
            Controls.Add(label5);
            Controls.Add(label6);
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
            Name = "CreateItem";
            Size = new Size(1113, 878);
            Load += CreateItem_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox TextItemName;
        private TextBox TextCategory;
        private Label label2;
        private TextBox TextBrandName;
        private Label label3;
        private TextBox TextUnitCost;
        private Label label4;
        private Button SaveButton;
        private Button ClearButton;
        private Label label6;
        private TextBox TextUnit;
        private Label label5;
    }
}
