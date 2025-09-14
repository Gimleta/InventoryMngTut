namespace InventoryMngTut
{
    partial class LoginPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginPage));
            panel1 = new Panel();
            loginButton = new Button();
            checkboxShowP = new CheckBox();
            labelClear = new Label();
            textPass = new TextBox();
            textUser = new TextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            xClose = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DodgerBlue;
            panel1.Controls.Add(loginButton);
            panel1.Controls.Add(checkboxShowP);
            panel1.Controls.Add(labelClear);
            panel1.Controls.Add(textPass);
            panel1.Controls.Add(textUser);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(192, 120);
            panel1.Name = "panel1";
            panel1.Size = new Size(350, 402);
            panel1.TabIndex = 0;
            // 
            // loginButton
            // 
            loginButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginButton.Location = new Point(137, 305);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(85, 36);
            loginButton.TabIndex = 3;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // checkboxShowP
            // 
            checkboxShowP.AutoSize = true;
            checkboxShowP.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkboxShowP.ForeColor = Color.Crimson;
            checkboxShowP.Location = new Point(172, 346);
            checkboxShowP.Name = "checkboxShowP";
            checkboxShowP.Size = new Size(175, 30);
            checkboxShowP.TabIndex = 7;
            checkboxShowP.Text = "Show Password";
            checkboxShowP.UseVisualStyleBackColor = true;
            checkboxShowP.CheckedChanged += checkboxShowP_CheckedChanged;
            // 
            // labelClear
            // 
            labelClear.AutoSize = true;
            labelClear.BackColor = Color.Transparent;
            labelClear.Font = new Font("Segoe UI Emoji", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelClear.ForeColor = Color.Crimson;
            labelClear.Location = new Point(46, 348);
            labelClear.Name = "labelClear";
            labelClear.Size = new Size(64, 28);
            labelClear.TabIndex = 6;
            labelClear.Text = "Clear";
            labelClear.Click += labelClear_Click;
            // 
            // textPass
            // 
            textPass.Location = new Point(62, 268);
            textPass.Name = "textPass";
            textPass.Size = new Size(229, 23);
            textPass.TabIndex = 5;
            textPass.UseSystemPasswordChar = true;
            textPass.TextChanged += textPass_TextChanged;
            // 
            // textUser
            // 
            textUser.Location = new Point(62, 230);
            textUser.Name = "textUser";
            textUser.Size = new Size(229, 23);
            textUser.TabIndex = 4;
            textUser.TextChanged += textUser_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(137, 88);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(89, 78);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(148, 34);
            label1.Name = "label1";
            label1.Size = new Size(66, 30);
            label1.TabIndex = 1;
            label1.Text = "Login";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(192, 55);
            label2.Name = "label2";
            label2.Size = new Size(362, 30);
            label2.TabIndex = 2;
            label2.Text = "INVENTORY MANAGEMENT SYSTEM";
            // 
            // xClose
            // 
            xClose.AutoSize = true;
            xClose.BackColor = Color.Transparent;
            xClose.Font = new Font("Cambria", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            xClose.ForeColor = SystemColors.Control;
            xClose.Location = new Point(677, -1);
            xClose.Name = "xClose";
            xClose.Size = new Size(45, 47);
            xClose.TabIndex = 16;
            xClose.Text = "X";
            xClose.Click += xClose_Click;
            // 
            // LoginPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(720, 639);
            Controls.Add(xClose);
            Controls.Add(label2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox textPass;
        private TextBox textUser;
        private CheckBox checkboxShowP;
        private Label labelClear;
        private Button loginButton;
        private Label xClose;
    }
}
