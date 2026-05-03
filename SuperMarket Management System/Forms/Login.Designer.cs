namespace SuperMarket_Management_System.Forms
{
    partial class Login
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label1 = new Label();
            label2 = new Label();
            txtusername = new TextBox();
            toolTip1 = new ToolTip(components);
            txtpassword = new TextBox();
            label3 = new Label();
            label4 = new Label();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Historic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(529, 2);
            label1.Name = "label1";
            label1.Size = new Size(34, 37);
            label1.TabIndex = 1;
            label1.Text = "X";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(46, 125, 50);
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Century Gothic", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(249, 168, 37);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(482, 44);
            label2.TabIndex = 2;
            label2.Text = "أهلا بك في تطبيق إدارة خير وبركة ";
            // 
            // txtusername
            // 
            txtusername.BackColor = Color.FromArgb(46, 125, 50);
            txtusername.BorderStyle = BorderStyle.None;
            txtusername.Cursor = Cursors.IBeam;
            txtusername.Font = new Font("Segoe UI Semilight", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtusername.ForeColor = Color.FromArgb(249, 168, 37);
            txtusername.Location = new Point(65, 117);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(255, 32);
            txtusername.TabIndex = 3;
            toolTip1.SetToolTip(txtusername, "أكتب اسم المستخدم");
            // 
            // toolTip1
            // 
            toolTip1.AutomaticDelay = 100;
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 100;
            toolTip1.ReshowDelay = 20;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            // 
            // txtpassword
            // 
            txtpassword.BackColor = Color.FromArgb(46, 125, 50);
            txtpassword.BorderStyle = BorderStyle.None;
            txtpassword.Cursor = Cursors.IBeam;
            txtpassword.Font = new Font("Segoe UI Semilight", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtpassword.ForeColor = Color.FromArgb(249, 168, 37);
            txtpassword.Location = new Point(65, 177);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '*';
            txtpassword.Size = new Size(255, 32);
            txtpassword.TabIndex = 6;
            toolTip1.SetToolTip(txtpassword, "أكتب كلمة المرور");
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Century Gothic", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(46, 125, 50);
            label3.Location = new Point(359, 113);
            label3.Name = "label3";
            label3.Size = new Size(170, 36);
            label3.TabIndex = 4;
            label3.Text = "User Name";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Century Gothic", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(46, 125, 50);
            label4.Location = new Point(371, 173);
            label4.Name = "label4";
            label4.Size = new Size(146, 36);
            label4.TabIndex = 5;
            label4.Text = "Password";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.FromArgb(46, 125, 50);
            btnlogin.Cursor = Cursors.Hand;
            btnlogin.FlatStyle = FlatStyle.Popup;
            btnlogin.Font = new Font("Gill Sans MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogin.ForeColor = Color.White;
            btnlogin.Location = new Point(199, 265);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(165, 51);
            btnlogin.TabIndex = 7;
            btnlogin.Text = "سجل دخول";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click_1;
            // 
            // Login
            // 
            AcceptButton = btnlogin;
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(165, 214, 167);
            ClientSize = new Size(564, 330);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtusername);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Login";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private TextBox txtusername;
        private ToolTip toolTip1;
        private Label label3;
        private Label label4;
        private TextBox txtpassword;
        private Button btnlogin;
    }
}