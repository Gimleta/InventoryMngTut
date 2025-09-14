namespace InventoryMngTut
{
    partial class ManageProducts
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label6 = new Label();
            xClose = new Label();
            label5 = new Label();
            panel2 = new Panel();
            datagridMngCategories = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            productQtyTb = new TextBox();
            productNameTb = new TextBox();
            productIdTb = new TextBox();
            homeButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            addButton = new Button();
            label4 = new Label();
            label7 = new Label();
            productDescTb = new TextBox();
            productPriceTb = new TextBox();
            productCategoryCombo = new ComboBox();
            productSearchCombo = new ComboBox();
            searchButton = new Button();
            refreshButton = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)datagridMngCategories).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Crimson;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(xClose);
            panel1.Controls.Add(label5);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1144, 126);
            panel1.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cambria", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(430, 72);
            label6.Name = "label6";
            label6.Size = new Size(272, 34);
            label6.TabIndex = 19;
            label6.Text = "MANAGE PRODUCTS";
            // 
            // xClose
            // 
            xClose.AutoSize = true;
            xClose.Font = new Font("Cambria", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            xClose.ForeColor = SystemColors.Control;
            xClose.Location = new Point(1096, 0);
            xClose.Name = "xClose";
            xClose.Size = new Size(45, 47);
            xClose.TabIndex = 15;
            xClose.Text = "X";
            xClose.Click += xClose_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Cambria", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(231, 25);
            label5.Name = "label5";
            label5.Size = new Size(673, 47);
            label5.TabIndex = 14;
            label5.Text = "INVENTORY MANAGEMENT SYSTEM";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Crimson;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 606);
            panel2.Name = "panel2";
            panel2.Size = new Size(1144, 23);
            panel2.TabIndex = 20;
            // 
            // datagridMngCategories
            // 
            datagridMngCategories.BackgroundColor = SystemColors.ButtonHighlight;
            datagridMngCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridMngCategories.Location = new Point(563, 215);
            datagridMngCategories.Name = "datagridMngCategories";
            datagridMngCategories.Size = new Size(442, 352);
            datagridMngCategories.TabIndex = 21;
            datagridMngCategories.CellContentClick += datagridMngCategories_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Crimson;
            label3.Location = new Point(12, 241);
            label3.Name = "label3";
            label3.Size = new Size(158, 26);
            label3.TabIndex = 27;
            label3.Text = "Product Quality";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Crimson;
            label2.Location = new Point(12, 186);
            label2.Name = "label2";
            label2.Size = new Size(145, 26);
            label2.TabIndex = 26;
            label2.Text = "Product Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Crimson;
            label1.Location = new Point(12, 131);
            label1.Name = "label1";
            label1.Size = new Size(111, 26);
            label1.TabIndex = 25;
            label1.Text = "Product ID";
            label1.Click += label1_Click;
            // 
            // productQtyTb
            // 
            productQtyTb.Location = new Point(12, 270);
            productQtyTb.Name = "productQtyTb";
            productQtyTb.Size = new Size(275, 23);
            productQtyTb.TabIndex = 24;
            // 
            // productNameTb
            // 
            productNameTb.Location = new Point(12, 215);
            productNameTb.Name = "productNameTb";
            productNameTb.Size = new Size(275, 23);
            productNameTb.TabIndex = 23;
            productNameTb.TextChanged += productNameTb_TextChanged;
            // 
            // productIdTb
            // 
            productIdTb.Location = new Point(12, 160);
            productIdTb.Name = "productIdTb";
            productIdTb.Size = new Size(275, 23);
            productIdTb.TabIndex = 22;
            // 
            // homeButton
            // 
            homeButton.BackColor = Color.Crimson;
            homeButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            homeButton.Location = new Point(113, 538);
            homeButton.Name = "homeButton";
            homeButton.Size = new Size(92, 41);
            homeButton.TabIndex = 31;
            homeButton.Text = "Home";
            homeButton.UseVisualStyleBackColor = false;
            homeButton.Click += homeButton_Click;
            // 
            // editButton
            // 
            editButton.BackColor = Color.Crimson;
            editButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editButton.Location = new Point(211, 491);
            editButton.Name = "editButton";
            editButton.Size = new Size(92, 41);
            editButton.TabIndex = 30;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = false;
            editButton.Click += editButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Crimson;
            deleteButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteButton.Location = new Point(113, 491);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(92, 41);
            deleteButton.TabIndex = 29;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // addButton
            // 
            addButton.BackColor = Color.Crimson;
            addButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addButton.Location = new Point(15, 491);
            addButton.Name = "addButton";
            addButton.Size = new Size(92, 41);
            addButton.TabIndex = 28;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Crimson;
            label4.Location = new Point(12, 351);
            label4.Name = "label4";
            label4.Size = new Size(198, 26);
            label4.TabIndex = 35;
            label4.Text = "Product Description";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Crimson;
            label7.Location = new Point(12, 296);
            label7.Name = "label7";
            label7.Size = new Size(138, 26);
            label7.TabIndex = 34;
            label7.Text = "Product Price";
            // 
            // productDescTb
            // 
            productDescTb.Location = new Point(12, 380);
            productDescTb.Name = "productDescTb";
            productDescTb.Size = new Size(275, 23);
            productDescTb.TabIndex = 26;
            // 
            // productPriceTb
            // 
            productPriceTb.Location = new Point(12, 325);
            productPriceTb.Name = "productPriceTb";
            productPriceTb.Size = new Size(275, 23);
            productPriceTb.TabIndex = 25;
            // 
            // productCategoryCombo
            // 
            productCategoryCombo.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold);
            productCategoryCombo.ForeColor = Color.Crimson;
            productCategoryCombo.FormattingEnabled = true;
            productCategoryCombo.Location = new Point(12, 427);
            productCategoryCombo.Name = "productCategoryCombo";
            productCategoryCombo.Size = new Size(275, 34);
            productCategoryCombo.TabIndex = 36;
            productCategoryCombo.Text = "Product Category";
            productCategoryCombo.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // productSearchCombo
            // 
            productSearchCombo.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold);
            productSearchCombo.ForeColor = Color.Crimson;
            productSearchCombo.FormattingEnabled = true;
            productSearchCombo.Location = new Point(563, 160);
            productSearchCombo.Name = "productSearchCombo";
            productSearchCombo.Size = new Size(275, 34);
            productSearchCombo.TabIndex = 37;
            productSearchCombo.Text = "Search Category";
            productSearchCombo.SelectedIndexChanged += productSearchCombo_SelectedIndexChanged;
            // 
            // searchButton
            // 
            searchButton.BackColor = Color.Crimson;
            searchButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            searchButton.Location = new Point(839, 157);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(92, 41);
            searchButton.TabIndex = 38;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = false;
            searchButton.Click += searchButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.Crimson;
            refreshButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            refreshButton.Location = new Point(932, 157);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(92, 41);
            refreshButton.TabIndex = 39;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += refreshButton_Click;
            // 
            // ManageProducts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 629);
            Controls.Add(refreshButton);
            Controls.Add(searchButton);
            Controls.Add(productSearchCombo);
            Controls.Add(productCategoryCombo);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(productDescTb);
            Controls.Add(productPriceTb);
            Controls.Add(homeButton);
            Controls.Add(editButton);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(productQtyTb);
            Controls.Add(productNameTb);
            Controls.Add(productIdTb);
            Controls.Add(datagridMngCategories);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManageProducts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += ManageProducts_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)datagridMngCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label6;
        private Label xClose;
        private Label label5;
        private Panel panel2;
        private DataGridView datagridMngCategories;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox productQtyTb;
        private TextBox productNameTb;
        private TextBox productIdTb;
        private Button homeButton;
        private Button editButton;
        private Button deleteButton;
        private Button addButton;
        private Label label4;
        private Label label7;
        private TextBox productDescTb;
        private TextBox productPriceTb;
        private ComboBox productCategoryCombo;
        private ComboBox productSearchCombo;
        private Button searchButton;
        private Button refreshButton;
    }
}