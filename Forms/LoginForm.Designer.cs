namespace Personal_Finance_Tracker.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnRegister = new Button();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.lblTitle = new Label();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.Location = new Point(50, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(300, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Finance Tracker Login";
            
            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new Point(50, 90);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(75, 20);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Username:";
            
            // txtUsername
            this.txtUsername.Location = new Point(50, 115);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new Size(300, 27);
            this.txtUsername.TabIndex = 2;
            
            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(50, 160);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(73, 20);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password:";
            
            // txtPassword
            this.txtPassword.Location = new Point(50, 185);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new Size(300, 27);
            this.txtPassword.TabIndex = 4;
            
            // btnLogin
            this.btnLogin.BackColor = Color.FromArgb(0, 123, 255);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(50, 235);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(140, 40);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            
            // btnRegister
            this.btnRegister.BackColor = Color.FromArgb(40, 167, 69);
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.Location = new Point(210, 235);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(140, 40);
            this.btnRegister.TabIndex = 6;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            
            // LoginForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 320);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Login - Finance Tracker";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
