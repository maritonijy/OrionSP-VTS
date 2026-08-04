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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateItem));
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
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(735, 270);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 0;
            label1.Text = "Item Name:";
            // 
            // TextItemName
            // 
            TextItemName.Anchor = AnchorStyles.Top;
            TextItemName.BackColor = Color.Snow;
            TextItemName.Location = new Point(846, 267);
            TextItemName.Margin = new Padding(2);
            TextItemName.Name = "TextItemName";
            TextItemName.Size = new Size(302, 27);
            TextItemName.TabIndex = 1;
            // 
            // TextCategory
            // 
            TextCategory.Anchor = AnchorStyles.Top;
            TextCategory.BackColor = Color.Snow;
            TextCategory.Location = new Point(846, 336);
            TextCategory.Margin = new Padding(2);
            TextCategory.Name = "TextCategory";
            TextCategory.Size = new Size(302, 27);
            TextCategory.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(750, 339);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 2;
            label2.Text = "Category:";
            // 
            // TextBrandName
            // 
            TextBrandName.Anchor = AnchorStyles.Top;
            TextBrandName.BackColor = Color.Snow;
            TextBrandName.Location = new Point(846, 405);
            TextBrandName.Margin = new Padding(2);
            TextBrandName.Name = "TextBrandName";
            TextBrandName.Size = new Size(302, 27);
            TextBrandName.TabIndex = 5;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(730, 408);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(101, 20);
            label3.TabIndex = 4;
            label3.Text = "Brand Name:";
            // 
            // TextUnitCost
            // 
            TextUnitCost.Anchor = AnchorStyles.Top;
            TextUnitCost.BackColor = Color.Snow;
            TextUnitCost.Location = new Point(846, 543);
            TextUnitCost.Margin = new Padding(2);
            TextUnitCost.Name = "TextUnitCost";
            TextUnitCost.Size = new Size(302, 27);
            TextUnitCost.TabIndex = 7;
            TextUnitCost.TextChanged += TextUnitCost_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(749, 546);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 6;
            label4.Text = "Unit Cost:";
            // 
            // SaveButton
            // 
            SaveButton.Anchor = AnchorStyles.Top;
            SaveButton.Location = new Point(846, 612);
            SaveButton.Margin = new Padding(2);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(106, 37);
            SaveButton.TabIndex = 8;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Top;
            ClearButton.Location = new Point(1042, 612);
            ClearButton.Margin = new Padding(2);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(106, 37);
            ClearButton.TabIndex = 9;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(825, 181);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(298, 50);
            label6.TabIndex = 23;
            label6.Text = "ADD NEW ITEM";
            // 
            // TextUnit
            // 
            TextUnit.Anchor = AnchorStyles.Top;
            TextUnit.BackColor = Color.Snow;
            TextUnit.Location = new Point(846, 474);
            TextUnit.Margin = new Padding(2);
            TextUnit.Name = "TextUnit";
            TextUnit.Size = new Size(302, 27);
            TextUnit.TabIndex = 25;
            TextUnit.TextChanged += TextUnit_TextChanged;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(784, 477);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(43, 20);
            label5.TabIndex = 24;
            label5.Text = "Unit:";
            // 
            // CreateItem
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.LightGray;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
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
            DoubleBuffered = true;
            Margin = new Padding(2);
            Name = "CreateItem";
            Size = new Size(1920, 1080);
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
