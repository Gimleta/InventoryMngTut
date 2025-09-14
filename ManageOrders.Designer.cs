namespace InventoryMngTut
{
    partial class ManageOrders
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
            datagridCustomerList = new DataGridView();
            label1 = new Label();
            categoryCombo = new ComboBox();
            datagridProducts = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            customerIdTb = new TextBox();
            orderIdTb = new TextBox();
            datetimeOrder = new DateTimePicker();
            label4 = new Label();
            panel2 = new Panel();
            datagridQuantity = new DataGridView();
            label7 = new Label();
            quantityTb = new TextBox();
            addOrderButton = new Button();
            label8 = new Label();
            customerNameTb = new TextBox();
            insertOrderButton = new Button();
            viewOrdersButton = new Button();
            totalValueLabel = new Label();
            label9 = new Label();
            homeButton = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)datagridCustomerList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)datagridProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)datagridQuantity).BeginInit();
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
            panel1.TabIndex = 3;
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
            // datagridCustomerList
            // 
            datagridCustomerList.BackgroundColor = SystemColors.ButtonHighlight;
            datagridCustomerList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridCustomerList.Location = new Point(49, 177);
            datagridCustomerList.Name = "datagridCustomerList";
            datagridCustomerList.Size = new Size(351, 199);
            datagridCustomerList.TabIndex = 22;
            datagridCustomerList.CellContentClick += datagridCustomerList_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DodgerBlue;
            label1.Location = new Point(143, 139);
            label1.Name = "label1";
            label1.Size = new Size(172, 26);
            label1.TabIndex = 26;
            label1.Text = "CUSTOMERS LIST";
            // 
            // categoryCombo
            // 
            categoryCombo.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold);
            categoryCombo.ForeColor = Color.Crimson;
            categoryCombo.FormattingEnabled = true;
            categoryCombo.Location = new Point(658, 132);
            categoryCombo.Name = "categoryCombo";
            categoryCombo.Size = new Size(275, 34);
            categoryCombo.TabIndex = 38;
            categoryCombo.Text = "Select Category";
            categoryCombo.SelectedIndexChanged += categoryCombo_SelectedIndexChanged;
            categoryCombo.SelectionChangeCommitted += categoryCombo_SelectionChangeCommitted;
            categoryCombo.RightToLeftChanged += categoryCombo_RightToLeftChanged;
            // 
            // datagridProducts
            // 
            datagridProducts.BackgroundColor = SystemColors.ButtonHighlight;
            datagridProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridProducts.Location = new Point(504, 177);
            datagridProducts.Name = "datagridProducts";
            datagridProducts.Size = new Size(601, 177);
            datagridProducts.TabIndex = 39;
            datagridProducts.CellContentClick += datagridProducts_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Crimson;
            label2.Location = new Point(49, 435);
            label2.Name = "label2";
            label2.Size = new Size(127, 26);
            label2.TabIndex = 43;
            label2.Text = "Customer ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Crimson;
            label3.Location = new Point(49, 380);
            label3.Name = "label3";
            label3.Size = new Size(92, 26);
            label3.TabIndex = 42;
            label3.Text = "Order ID";
            // 
            // customerIdTb
            // 
            customerIdTb.Location = new Point(49, 464);
            customerIdTb.Name = "customerIdTb";
            customerIdTb.Size = new Size(275, 23);
            customerIdTb.TabIndex = 41;
            customerIdTb.TextChanged += productNameTb_TextChanged;
            // 
            // orderIdTb
            // 
            orderIdTb.Location = new Point(49, 409);
            orderIdTb.Name = "orderIdTb";
            orderIdTb.Size = new Size(275, 23);
            orderIdTb.TabIndex = 40;
            // 
            // datetimeOrder
            // 
            datetimeOrder.Location = new Point(49, 577);
            datetimeOrder.Name = "datetimeOrder";
            datetimeOrder.Size = new Size(200, 23);
            datetimeOrder.TabIndex = 44;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DodgerBlue;
            label4.Location = new Point(49, 548);
            label4.Name = "label4";
            label4.Size = new Size(131, 26);
            label4.TabIndex = 45;
            label4.Text = "ORDER DATE";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Crimson;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 606);
            panel2.Name = "panel2";
            panel2.Size = new Size(1144, 23);
            panel2.TabIndex = 46;
            // 
            // datagridQuantity
            // 
            datagridQuantity.BackgroundColor = SystemColors.ButtonHighlight;
            datagridQuantity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridQuantity.Location = new Point(504, 420);
            datagridQuantity.Name = "datagridQuantity";
            datagridQuantity.Size = new Size(601, 181);
            datagridQuantity.TabIndex = 47;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DodgerBlue;
            label7.Location = new Point(465, 379);
            label7.Name = "label7";
            label7.Size = new Size(92, 26);
            label7.TabIndex = 48;
            label7.Text = "Quantity";
            // 
            // quantityTb
            // 
            quantityTb.Location = new Point(553, 382);
            quantityTb.Name = "quantityTb";
            quantityTb.Size = new Size(159, 23);
            quantityTb.TabIndex = 49;
            // 
            // addOrderButton
            // 
            addOrderButton.BackColor = Color.Crimson;
            addOrderButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addOrderButton.Location = new Point(718, 373);
            addOrderButton.Name = "addOrderButton";
            addOrderButton.Size = new Size(151, 41);
            addOrderButton.TabIndex = 50;
            addOrderButton.Text = "Add To Order";
            addOrderButton.UseVisualStyleBackColor = false;
            addOrderButton.Click += addOrderButton_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Crimson;
            label8.Location = new Point(49, 493);
            label8.Name = "label8";
            label8.Size = new Size(161, 26);
            label8.TabIndex = 53;
            label8.Text = "Customer Name";
            // 
            // customerNameTb
            // 
            customerNameTb.Location = new Point(49, 522);
            customerNameTb.Name = "customerNameTb";
            customerNameTb.Size = new Size(275, 23);
            customerNameTb.TabIndex = 52;
            // 
            // insertOrderButton
            // 
            insertOrderButton.BackColor = Color.Crimson;
            insertOrderButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            insertOrderButton.Location = new Point(340, 459);
            insertOrderButton.Name = "insertOrderButton";
            insertOrderButton.Size = new Size(117, 41);
            insertOrderButton.TabIndex = 54;
            insertOrderButton.Text = "Insert Order";
            insertOrderButton.UseVisualStyleBackColor = false;
            insertOrderButton.Click += insertOrderButton_Click;
            // 
            // viewOrdersButton
            // 
            viewOrdersButton.BackColor = Color.Crimson;
            viewOrdersButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            viewOrdersButton.Location = new Point(340, 510);
            viewOrdersButton.Name = "viewOrdersButton";
            viewOrdersButton.Size = new Size(117, 41);
            viewOrdersButton.TabIndex = 55;
            viewOrdersButton.Text = "View Orders";
            viewOrdersButton.UseVisualStyleBackColor = false;
            viewOrdersButton.Click += viewOrdersButton_Click;
            // 
            // totalValueLabel
            // 
            totalValueLabel.AutoSize = true;
            totalValueLabel.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalValueLabel.ForeColor = Color.Black;
            totalValueLabel.Location = new Point(1000, 379);
            totalValueLabel.Name = "totalValueLabel";
            totalValueLabel.Size = new Size(70, 26);
            totalValueLabel.TabIndex = 56;
            totalValueLabel.Text = "Total: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DodgerBlue;
            label9.Location = new Point(912, 380);
            label9.Name = "label9";
            label9.Size = new Size(91, 26);
            label9.TabIndex = 57;
            label9.Text = "Total Rs.";
            // 
            // homeButton
            // 
            homeButton.BackColor = Color.Crimson;
            homeButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            homeButton.Location = new Point(350, 560);
            homeButton.Name = "homeButton";
            homeButton.Size = new Size(92, 41);
            homeButton.TabIndex = 58;
            homeButton.Text = "Home";
            homeButton.UseVisualStyleBackColor = false;
            homeButton.Click += homeButton_Click;
            // 
            // ManageOrders
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 629);
            Controls.Add(homeButton);
            Controls.Add(label9);
            Controls.Add(totalValueLabel);
            Controls.Add(viewOrdersButton);
            Controls.Add(insertOrderButton);
            Controls.Add(label8);
            Controls.Add(customerNameTb);
            Controls.Add(addOrderButton);
            Controls.Add(quantityTb);
            Controls.Add(label7);
            Controls.Add(datagridQuantity);
            Controls.Add(panel2);
            Controls.Add(label4);
            Controls.Add(datetimeOrder);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(customerIdTb);
            Controls.Add(orderIdTb);
            Controls.Add(datagridProducts);
            Controls.Add(categoryCombo);
            Controls.Add(label1);
            Controls.Add(datagridCustomerList);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManageOrders";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ManageOrders";
            Load += ManageOrders_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)datagridCustomerList).EndInit();
            ((System.ComponentModel.ISupportInitialize)datagridProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)datagridQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label6;
        private Label xClose;
        private Label label5;
        private DataGridView datagridCustomerList;
        private Label label1;
        private ComboBox categoryCombo;
        private DataGridView datagridProducts;
        private Label label2;
        private Label label3;
        private TextBox customerIdTb;
        private TextBox orderIdTb;
        private DateTimePicker datetimeOrder;
        private Label label4;
        private Panel panel2;
        private DataGridView datagridQuantity;
        private Label label7;
        private TextBox quantityTb;
        private Button addOrderButton;
        private Label label8;
        private TextBox customerNameTb;
        private Button insertOrderButton;
        private Button viewOrdersButton;
        private Label totalValueLabel;
        private Label label9;
        private Button homeButton;
    }
}