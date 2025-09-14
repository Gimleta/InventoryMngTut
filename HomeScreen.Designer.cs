namespace InventoryMngTut
{
    partial class HomeScreen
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
            label5 = new Label();
            label6 = new Label();
            manageCategoriesLabel = new Label();
            manageOrdersLabel = new Label();
            manageCustomersLabel = new Label();
            manageProductsLabel = new Label();
            manageUsersLabel = new Label();
            xClose = new Label();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Cambria", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(88, 9);
            label5.Name = "label5";
            label5.Size = new Size(673, 47);
            label5.TabIndex = 15;
            label5.Text = "INVENTORY MANAGEMENT SYSTEM";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cambria", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(321, 56);
            label6.Name = "label6";
            label6.Size = new Size(203, 34);
            label6.TabIndex = 20;
            label6.Text = "HOME SCREEN";
            // 
            // manageCategoriesLabel
            // 
            manageCategoriesLabel.AutoSize = true;
            manageCategoriesLabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            manageCategoriesLabel.ForeColor = Color.Red;
            manageCategoriesLabel.Location = new Point(43, 203);
            manageCategoriesLabel.Name = "manageCategoriesLabel";
            manageCategoriesLabel.Size = new Size(248, 37);
            manageCategoriesLabel.TabIndex = 21;
            manageCategoriesLabel.Text = "Manage Categories";
            manageCategoriesLabel.Click += manageCategoriesLabel_Click;
            // 
            // manageOrdersLabel
            // 
            manageOrdersLabel.AutoSize = true;
            manageOrdersLabel.Font = new Font("Segoe UI", 20.25F);
            manageOrdersLabel.ForeColor = Color.Red;
            manageOrdersLabel.Location = new Point(321, 273);
            manageOrdersLabel.Name = "manageOrdersLabel";
            manageOrdersLabel.Size = new Size(200, 37);
            manageOrdersLabel.TabIndex = 22;
            manageOrdersLabel.Text = "Manage Orders";
            manageOrdersLabel.Click += manageOrdersLabel_Click;
            // 
            // manageCustomersLabel
            // 
            manageCustomersLabel.AutoSize = true;
            manageCustomersLabel.Font = new Font("Segoe UI", 20.25F);
            manageCustomersLabel.ForeColor = Color.Red;
            manageCustomersLabel.Location = new Point(538, 203);
            manageCustomersLabel.Name = "manageCustomersLabel";
            manageCustomersLabel.Size = new Size(246, 37);
            manageCustomersLabel.TabIndex = 23;
            manageCustomersLabel.Text = "Manage Customers";
            manageCustomersLabel.Click += manageCustomersLabel_Click;
            // 
            // manageProductsLabel
            // 
            manageProductsLabel.AutoSize = true;
            manageProductsLabel.Font = new Font("Segoe UI", 20.25F);
            manageProductsLabel.ForeColor = Color.Red;
            manageProductsLabel.Location = new Point(52, 360);
            manageProductsLabel.Name = "manageProductsLabel";
            manageProductsLabel.Size = new Size(224, 37);
            manageProductsLabel.TabIndex = 24;
            manageProductsLabel.Text = "Manage Products";
            manageProductsLabel.Click += manageProductsLabel_Click;
            // 
            // manageUsersLabel
            // 
            manageUsersLabel.AutoSize = true;
            manageUsersLabel.Font = new Font("Segoe UI", 20.25F);
            manageUsersLabel.ForeColor = Color.Red;
            manageUsersLabel.Location = new Point(574, 349);
            manageUsersLabel.Name = "manageUsersLabel";
            manageUsersLabel.Size = new Size(185, 37);
            manageUsersLabel.TabIndex = 25;
            manageUsersLabel.Text = "Manage Users";
            manageUsersLabel.Click += manageUsersLabel_Click;
            // 
            // xClose
            // 
            xClose.AutoSize = true;
            xClose.Font = new Font("Cambria", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            xClose.ForeColor = Color.White;
            xClose.Location = new Point(804, -1);
            xClose.Name = "xClose";
            xClose.Size = new Size(43, 47);
            xClose.TabIndex = 26;
            xClose.Text = "X";
            xClose.Click += xClose_Click;
            // 
            // HomeScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkBlue;
            ClientSize = new Size(848, 516);
            Controls.Add(xClose);
            Controls.Add(manageUsersLabel);
            Controls.Add(manageProductsLabel);
            Controls.Add(manageCustomersLabel);
            Controls.Add(manageOrdersLabel);
            Controls.Add(manageCategoriesLabel);
            Controls.Add(label6);
            Controls.Add(label5);
            FormBorderStyle = FormBorderStyle.None;
            Name = "HomeScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HomeScreen";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label6;
        private Label manageCategoriesLabel;
        private Label manageOrdersLabel;
        private Label manageCustomersLabel;
        private Label manageProductsLabel;
        private Label manageUsersLabel;
        private Label xClose;
    }
}