namespace InventoryMngTut
{
    partial class ManageCategories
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
            homeButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            addButton = new Button();
            label2 = new Label();
            label1 = new Label();
            categoriesNameTb = new TextBox();
            categoriesIdTb = new TextBox();
            datagridMngCategories = new DataGridView();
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
            label6.Location = new Point(417, 72);
            label6.Name = "label6";
            label6.Size = new Size(296, 34);
            label6.TabIndex = 19;
            label6.Text = "MANAGE CATEGORIES";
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
            panel2.TabIndex = 3;
            // 
            // homeButton
            // 
            homeButton.BackColor = Color.Crimson;
            homeButton.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            homeButton.Location = new Point(184, 451);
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
            editButton.Location = new Point(282, 404);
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
            deleteButton.Location = new Point(184, 404);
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
            addButton.Location = new Point(86, 404);
            addButton.Name = "addButton";
            addButton.Size = new Size(92, 41);
            addButton.TabIndex = 14;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Crimson;
            label2.Location = new Point(104, 290);
            label2.Name = "label2";
            label2.Size = new Size(172, 26);
            label2.TabIndex = 21;
            label2.Text = "Categories Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Crimson;
            label1.Location = new Point(104, 217);
            label1.Name = "label1";
            label1.Size = new Size(138, 26);
            label1.TabIndex = 20;
            label1.Text = "Categories ID";
            // 
            // categoriesNameTb
            // 
            categoriesNameTb.Location = new Point(93, 319);
            categoriesNameTb.Name = "categoriesNameTb";
            categoriesNameTb.Size = new Size(275, 23);
            categoriesNameTb.TabIndex = 19;
            // 
            // categoriesIdTb
            // 
            categoriesIdTb.Location = new Point(93, 246);
            categoriesIdTb.Name = "categoriesIdTb";
            categoriesIdTb.Size = new Size(275, 23);
            categoriesIdTb.TabIndex = 18;
            // 
            // datagridMngCategories
            // 
            datagridMngCategories.BackgroundColor = SystemColors.ButtonHighlight;
            datagridMngCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridMngCategories.Location = new Point(581, 182);
            datagridMngCategories.Name = "datagridMngCategories";
            datagridMngCategories.Size = new Size(442, 352);
            datagridMngCategories.TabIndex = 22;
            datagridMngCategories.CellContentClick += datagridMngCategories_CellContentClick;
            // 
            // ManageCategories
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 629);
            Controls.Add(datagridMngCategories);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(categoriesNameTb);
            Controls.Add(categoriesIdTb);
            Controls.Add(homeButton);
            Controls.Add(editButton);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManageCategories";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ManageCategories";
            Load += ManageCategories_Load;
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
        private Button homeButton;
        private Button editButton;
        private Button deleteButton;
        private Button addButton;
        private Label label2;
        private Label label1;
        private TextBox categoriesNameTb;
        private TextBox categoriesIdTb;
        private DataGridView datagridMngCategories;
    }
}