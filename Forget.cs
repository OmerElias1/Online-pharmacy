namespace OnlinePharmacy
{
    partial class Forget
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Forget));
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            labelTitle = new Label();
            txtUsername = new TextBox();
            txtNewPassword = new TextBox();
            btnSubmit = new Button();
            buttonClose = new Button();
            pictureBoxUser = new PictureBox();
            pictureBoxPass = new PictureBox();
            labelUsername = new Label();
            labelPassword = new Label();
            labelHeader = new Label();

            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxUser).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPass).BeginInit();
            SuspendLayout();

      
            panel1.BackColor = System.Drawing.Color.FromArgb(41, 39, 40);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(180, 450);
            panel1.TabIndex = 0;

           
            panel2.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new System.Drawing.Point(180, 0);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(620, 10);
            panel2.TabIndex = 1;

    
            panel3.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
            panel3.Controls.Add(pictureBox1);
            panel3.Location = new System.Drawing.Point(268, -1);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(124, 131);
            panel3.TabIndex = 2;

         
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(16, 14);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(92, 92);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;

        
            labelTitle.AutoSize = true;
            labelTitle.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelTitle.Location = new System.Drawing.Point(405, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new System.Drawing.Size(187, 24);
            labelTitle.TabIndex = 3;
            labelTitle.Text = "Online Pharmacy";

        
            labelHeader.AutoSize = true;
            labelHeader.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelHeader.Location = new System.Drawing.Point(500, 106);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new System.Drawing.Size(210, 24);
            labelHeader.TabIndex = 4;
            labelHeader.Text = "Password Recovery";

        
            pictureBoxUser.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
            pictureBoxUser.Location = new System.Drawing.Point(323, 180);
            pictureBoxUser.Name = "pictureBoxUser";
            pictureBoxUser.Size = new System.Drawing.Size(76, 68);
            pictureBoxUser.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxUser.TabIndex = 5;
            pictureBoxUser.TabStop = false;

            
            pictureBoxPass.Image = (System.Drawing.Image)resources.GetObject("pictureBox3.Image");
            pictureBoxPass.Location = new System.Drawing.Point(309, 270);
            pictureBoxPass.Name = "pictureBoxPass";
            pictureBoxPass.Size = new System.Drawing.Size(111, 108);
            pictureBoxPass.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPass.TabIndex = 6;
            pictureBoxPass.TabStop = false;

           
            labelUsername.AutoSize = true;
            labelUsername.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelUsername.Location = new System.Drawing.Point(431, 180);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new System.Drawing.Size(91, 21);
            labelUsername.TabIndex = 7;
            labelUsername.Text = "Username";

 
            txtUsername.Location = new System.Drawing.Point(431, 210);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new System.Drawing.Size(388, 23);
            txtUsername.TabIndex = 8;

            labelPassword.AutoSize = true;
            labelPassword.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelPassword.Location = new System.Drawing.Point(431, 270);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new System.Drawing.Size(124, 21);
            labelPassword.TabIndex = 9;
            labelPassword.Text = "New Password";

       
            txtNewPassword.Location = new System.Drawing.Point(431, 300);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '*';
            txtNewPassword.PlaceholderText = "New Password";
            txtNewPassword.Size = new System.Drawing.Size(388, 23);
            txtNewPassword.TabIndex = 10;

        
            btnSubmit.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnSubmit.Location = new System.Drawing.Point(570, 370);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new System.Drawing.Size(114, 32);
            btnSubmit.TabIndex = 11;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += button1_Click;

        =
            buttonClose.FlatAppearance.BorderSize = 0;
            buttonClose.FlatStyle = FlatStyle.Flat;
            buttonClose.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            buttonClose.ForeColor = System.Drawing.Color.White;
            buttonClose.Image = (System.Drawing.Image)resources.GetObject("button5.Image");
            buttonClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonClose.Location = new System.Drawing.Point(720, 12);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new System.Drawing.Size(63, 33);
            buttonClose.TabIndex = 12;
            buttonClose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += (s, e) => this.Close();

     =
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(buttonClose);
            Controls.Add(btnSubmit);
            Controls.Add(txtNewPassword);
            Controls.Add(labelPassword);
            Controls.Add(txtUsername);
            Controls.Add(labelUsername);
            Controls.Add(pictureBoxPass);
            Controls.Add(pictureBoxUser);
            Controls.Add(labelHeader);
            Controls.Add(labelTitle);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Forget";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Recovery";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxUser).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPass).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Label labelTitle;
        private Label labelHeader;
        private PictureBox pictureBoxUser;
        private PictureBox pictureBoxPass;
        private Label labelUsername;
        private TextBox txtUsername;
        private Label labelPassword;
        private TextBox txtNewPassword;
        private Button btnSubmit;
        private Button buttonClose;
    }
}
