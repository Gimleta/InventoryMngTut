namespace InventoryMngTut
{
    partial class ManageUsers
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
            xClose = new Label();
            label5 = new Label();
            panel2 = new Panel();
            userTb = new TextBox();
            fullnameTb = new TextBox();
            passwordTb = new TextBox();
            phoneTb = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            addButton = new Button();
            deleteButton = new Button();
            editButton = new Button();
            homeButton = new Button();
            datagridMngUsers = new DataGridView();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)datagridMngUsers).BeginInit();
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
            panel1.TabIndex = 0;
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
            panel2.TabIndex = 1;
            // 
            // userTb
            // 
            userTb.Location = new Point(32, 197);
            userTb.Name = "userTb";
            userTb.Size = new Size(275, 23);
            userTb.TabIndex = 2;
            // 
            // fullnameTb
            // 
            fullnameTb.Location = new Point(32, 270);
            fullnameTb.Name = "fullnameTb";
            fullnameTb.Size = new Size(275, 23);
            fullnameTb.TabIndex = 3;
            // 
            // passwordTb
            // 
            passwordTb.Location = new Point(32, 341);
            passwordTb.Name = "passwordTb";
            passwordTb.Size = new Size(275, 23);
            passwordTb.TabIndex = 4;
            // 
            // phoneTb
            // 
            phoneTb.Location = new Point(32, 412);
            phoneTb.Name = "phoneTb";
            phoneTb.Size = new Size(275, 23);
            phoneTb.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Crimson;
            label1.Location = new Point(43, 168);
            label1.Name = "label1";
            label1.Size = new Size(105, 26);
            label1.TabIndex = 6;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Crimson;
            label2.Location = new Point(43, 241);
            label2.Name = "label2";
            label2.Size = new Size(106, 26);
            label2.TabIndex = 7;
            label2.Text = "Full Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Crimson;
            label3.Location = new Point(43, 312);
            label3.Name = "label3";
            label3.Size = new Size(100, 26);
            label3.TabIndex = 8;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Crimson;
            label4.Location = new Point(43, 383);
            label4.Name = "label4";
            label4.Size = new Size(110, 26);
            label4.TabIndex = 9;
            label4.Text = "Telephone";
            // 
            // addButton
            // 
            addButton.BackColor = Color.Crimson;
            addButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addButton.Location = new Point(22, 477);
            addButton.Name = "addButton";
            addButton.Size = new Size(92, 41);
            addButton.TabIndex = 10;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Crimson;
            deleteButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteButton.Location = new Point(120, 477);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(92, 41);
            deleteButton.TabIndex = 11;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // editButton
            // 
            editButton.BackColor = Color.Crimson;
            editButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editButton.Location = new Point(218, 477);
            editButton.Name = "editButton";
            editButton.Size = new Size(92, 41);
            editButton.TabIndex = 12;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = false;
            editButton.Click += editButton_Click;
            // 
            // homeButton
            // 
            homeButton.BackColor = Color.Crimson;
            homeButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            homeButton.Location = new Point(120, 524);
            homeButton.Name = "homeButton";
            homeButton.Size = new Size(92, 41);
            homeButton.TabIndex = 13;
            homeButton.Text = "Home";
            homeButton.UseVisualStyleBackColor = false;
            homeButton.Click += homeButton_Click;
            // 
            // datagridMngUsers
            // 
            datagridMngUsers.BackgroundColor = SystemColors.ButtonHighlight;
            datagridMngUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridMngUsers.Location = new Point(570, 188);
            datagridMngUsers.Name = "datagridMngUsers";
            datagridMngUsers.Size = new Size(442, 352);
            datagridMngUsers.TabIndex = 14;
            datagridMngUsers.CellContentClick += datagridMngUsers_CellContentClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cambria", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(454, 72);
            label6.Name = "label6";
            label6.Size = new Size(217, 34);
            label6.TabIndex = 16;
            label6.Text = "MANAGE USERS";
            // 
            // ManageUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 629);
            Controls.Add(datagridMngUsers);
            Controls.Add(homeButton);
            Controls.Add(editButton);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(phoneTb);
            Controls.Add(passwordTb);
            Controls.Add(fullnameTb);
            Controls.Add(userTb);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManageUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += ManageUsers_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)datagridMngUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox userTb;
        private TextBox fullnameTb;
        private TextBox passwordTb;
        private TextBox phoneTb;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button addButton;
        private Button deleteButton;
        private Button editButton;
        private Button homeButton;
        private Label label5;
        private DataGridView datagridMngUsers;
        private Label xClose;
        private Label label6;
    }
}