namespace SuperMarket_Management_System.Forms
{
    partial class Home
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            panel1 = new Panel();
            radioBtnStorage = new RadioButton();
            radioBtnReports = new RadioButton();
            radioBtnHome = new RadioButton();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(46, 125, 50);
            panel1.Controls.Add(radioBtnStorage);
            panel1.Controls.Add(radioBtnReports);
            panel1.Controls.Add(radioBtnHome);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 721);
            panel1.TabIndex = 0;
            // 
            // radioBtnStorage
            // 
            radioBtnStorage.Appearance = Appearance.Button;
            radioBtnStorage.BackColor = Color.FromArgb(46, 125, 50);
            radioBtnStorage.Cursor = Cursors.Hand;
            radioBtnStorage.FlatAppearance.BorderSize = 0;
            radioBtnStorage.FlatStyle = FlatStyle.Popup;
            radioBtnStorage.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioBtnStorage.ForeColor = Color.FromArgb(249, 168, 37);
            radioBtnStorage.Location = new Point(0, 200);
            radioBtnStorage.Name = "radioBtnStorage";
            radioBtnStorage.Size = new Size(200, 44);
            radioBtnStorage.TabIndex = 7;
            radioBtnStorage.TabStop = true;
            radioBtnStorage.Text = "🏪 المخزن";
            radioBtnStorage.UseVisualStyleBackColor = false;
            // 
            // radioBtnReports
            // 
            radioBtnReports.Appearance = Appearance.Button;
            radioBtnReports.BackColor = Color.FromArgb(46, 125, 50);
            radioBtnReports.Cursor = Cursors.Hand;
            radioBtnReports.FlatAppearance.BorderSize = 0;
            radioBtnReports.FlatStyle = FlatStyle.Popup;
            radioBtnReports.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioBtnReports.ForeColor = Color.FromArgb(249, 168, 37);
            radioBtnReports.Location = new Point(0, 250);
            radioBtnReports.Name = "radioBtnReports";
            radioBtnReports.Size = new Size(200, 44);
            radioBtnReports.TabIndex = 6;
            radioBtnReports.TabStop = true;
            radioBtnReports.Text = "🗒 التقارير";
            radioBtnReports.UseVisualStyleBackColor = false;
            // 
            // radioBtnHome
            // 
            radioBtnHome.Appearance = Appearance.Button;
            radioBtnHome.BackColor = Color.FromArgb(46, 125, 50);
            radioBtnHome.Cursor = Cursors.Hand;
            radioBtnHome.FlatAppearance.BorderSize = 0;
            radioBtnHome.FlatStyle = FlatStyle.Popup;
            radioBtnHome.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioBtnHome.ForeColor = Color.FromArgb(249, 168, 37);
            radioBtnHome.Location = new Point(0, 150);
            radioBtnHome.Name = "radioBtnHome";
            radioBtnHome.Size = new Size(200, 44);
            radioBtnHome.TabIndex = 5;
            radioBtnHome.TabStop = true;
            radioBtnHome.Text = "🏠 الرئيسية   ";
            radioBtnHome.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Location = new Point(3, 142);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 2);
            panel2.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(22, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(159, 120);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(165, 214, 167);
            ClientSize = new Size(1282, 721);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Home";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            FormClosed += Home_FormClosed;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private RadioButton radioBtnHome;
        private RadioButton radioBtnStorage;
        private RadioButton radioBtnReports;
    }
}