namespace InventoryMngTut
{
    partial class ManageCustomers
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
            customerPhoneTb = new TextBox();
            customerNameTb = new TextBox();
            customerIdTb = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            homeButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            addButton = new Button();
            datagridMngCustomers = new DataGridView();
            panel2 = new Panel();
            panel5 = new Panel();
            label9 = new Label();
            dateLabel = new Label();
            panel4 = new Panel();
            label7 = new Label();
            amountLabel = new Label();
            panel3 = new Panel();
            label4 = new Label();
            countLabel = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)datagridMngCustomers).BeginInit();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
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
            panel1.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cambria", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(423, 72);
            label6.Name = "label6";
            label6.Size = new Size(293, 34);
            label6.TabIndex = 19;
            label6.Text = "MANAGE CUSTOMERS";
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
            // customerPhoneTb
            // 
            customerPhoneTb.Location = new Point(81, 346);
            customerPhoneTb.Name = "customerPhoneTb";
            customerPhoneTb.Size = new Size(275, 23);
            customerPhoneTb.TabIndex = 7;
            // 
            // customerNameTb
            // 
            customerNameTb.Location = new Point(81, 275);
            customerNameTb.Name = "customerNameTb";
            customerNameTb.Size = new Size(275, 23);
            customerNameTb.TabIndex = 6;
            // 
            // customerIdTb
            // 
            customerIdTb.Location = new Point(81, 202);
            customerIdTb.Name = "customerIdTb";
            customerIdTb.Size = new Size(275, 23);
            customerIdTb.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Crimson;
            label3.Location = new Point(81, 307);
            label3.Name = "label3";
            label3.Size = new Size(166, 26);
            label3.TabIndex = 11;
            label3.Text = "Customer Phone";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Crimson;
            label2.Location = new Point(81, 236);
            label2.Name = "label2";
            label2.Size = new Size(161, 26);
            label2.TabIndex = 10;
            label2.Text = "Customer Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Crimson;
            label1.Location = new Point(81, 163);
            label1.Name = "label1";
            label1.Size = new Size(127, 26);
            label1.TabIndex = 9;
            label1.Text = "Customer ID";
            // 
            // homeButton
            // 
            homeButton.BackColor = Color.Crimson;
            homeButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            homeButton.Location = new Point(174, 436);
            homeButton.Name = "homeButton";
            homeButton.Size = new Size(92, 41);
            homeButton.TabIndex = 17;
            homeButton.Text = "Home";
            homeButton.UseVisualStyleBackColor = false;
            homeButton.Click += homeButton_Click;
            // 
            // editButton
            // 
            editButton.BackColor = Color.Crimson;
            editButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editButton.Location = new Point(272, 389);
            editButton.Name = "editButton";
            editButton.Size = new Size(92, 41);
            editButton.TabIndex = 16;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = false;
            editButton.Click += editButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Crimson;
            deleteButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteButton.Location = new Point(174, 389);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(92, 41);
            deleteButton.TabIndex = 15;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // addButton
            // 
            addButton.BackColor = Color.Crimson;
            addButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addButton.Location = new Point(76, 389);
            addButton.Name = "addButton";
            addButton.Size = new Size(92, 41);
            addButton.TabIndex = 14;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // datagridMngCustomers
            // 
            datagridMngCustomers.BackgroundColor = SystemColors.ButtonHighlight;
            datagridMngCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridMngCustomers.Location = new Point(633, 175);
            datagridMngCustomers.Name = "datagridMngCustomers";
            datagridMngCustomers.Size = new Size(442, 352);
            datagridMngCustomers.TabIndex = 18;
            datagridMngCustomers.CellContentClick += datagridMngCustomers_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Crimson;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 606);
            panel2.Name = "panel2";
            panel2.Size = new Size(1144, 23);
            panel2.TabIndex = 19;
            // 
            // panel5
            // 
            panel5.BackColor = Color.DodgerBlue;
            panel5.Controls.Add(label9);
            panel5.Controls.Add(dateLabel);
            panel5.Location = new Point(418, 505);
            panel5.Name = "panel5";
            panel5.Size = new Size(141, 78);
            panel5.TabIndex = 25;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Cambria", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.Control;
            label9.Location = new Point(3, 5);
            label9.Name = "label9";
            label9.Size = new Size(102, 15);
            label9.TabIndex = 21;
            label9.Text = "Last Order Date";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new Font("Cambria", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateLabel.ForeColor = SystemColors.Control;
            dateLabel.Location = new Point(5, 38);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(31, 14);
            dateLabel.TabIndex = 20;
            dateLabel.Text = "Date";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Teal;
            panel4.Controls.Add(label7);
            panel4.Controls.Add(amountLabel);
            panel4.Location = new Point(234, 505);
            panel4.Name = "panel4";
            panel4.Size = new Size(141, 78);
            panel4.TabIndex = 24;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Cambria", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.Control;
            label7.Location = new Point(3, 5);
            label7.Name = "label7";
            label7.Size = new Size(94, 15);
            label7.TabIndex = 21;
            label7.Text = "Order Amount";
            // 
            // amountLabel
            // 
            amountLabel.AutoSize = true;
            amountLabel.Font = new Font("Cambria", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            amountLabel.ForeColor = SystemColors.Control;
            amountLabel.Location = new Point(19, 30);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new Size(84, 25);
            amountLabel.TabIndex = 20;
            amountLabel.Text = "Amount";
            // 
            // panel3
            // 
            panel3.BackColor = Color.MediumVioletRed;
            panel3.Controls.Add(label4);
            panel3.Controls.Add(countLabel);
            panel3.Location = new Point(52, 505);
            panel3.Name = "panel3";
            panel3.Size = new Size(141, 78);
            panel3.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Cambria", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.Control;
            label4.Location = new Point(3, 5);
            label4.Name = "label4";
            label4.Size = new Size(81, 15);
            label4.TabIndex = 21;
            label4.Text = "Order Count";
            // 
            // countLabel
            // 
            countLabel.AutoSize = true;
            countLabel.Font = new Font("Cambria", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            countLabel.ForeColor = SystemColors.Control;
            countLabel.Location = new Point(19, 30);
            countLabel.Name = "countLabel";
            countLabel.Size = new Size(75, 25);
            countLabel.TabIndex = 20;
            countLabel.Text = "Orders";
            // 
            // ManageCustomers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 629);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(datagridMngCustomers);
            Controls.Add(homeButton);
            Controls.Add(editButton);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(customerPhoneTb);
            Controls.Add(customerNameTb);
            Controls.Add(customerIdTb);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManageCustomers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += ManageCustomers_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)datagridMngCustomers).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label xClose;
        private Label label5;
        private TextBox customerPhoneTb;
        private TextBox customerNameTb;
        private TextBox customerIdTb;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button homeButton;
        private Button editButton;
        private Button deleteButton;
        private Button addButton;
        private DataGridView datagridMngCustomers;
        private Label label6;
        private Panel panel2;
        private Panel panel5;
        private Label label9;
        private Label dateLabel;
        private Panel panel4;
        private Label label7;
        private Label amountLabel;
        private Panel panel3;
        private Label label4;
        private Label countLabel;
    }
}