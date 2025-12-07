namespace SequorFrontend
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
            headerLogin = new Panel();
            welcomeLabel = new Label();
            insertEmailLabel = new Label();
            emailInputLabel = new TextBox();
            loginButton = new Button();
            headerLogin.SuspendLayout();
            SuspendLayout();
            // 
            // headerLogin
            // 
            headerLogin.BackColor = Color.FromArgb(51, 51, 76);
            headerLogin.Controls.Add(welcomeLabel);
            headerLogin.Dock = DockStyle.Top;
            headerLogin.Location = new Point(0, 0);
            headerLogin.Name = "headerLogin";
            headerLogin.Size = new Size(413, 87);
            headerLogin.TabIndex = 0;
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(141, 27);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(144, 25);
            welcomeLabel.TabIndex = 0;
            welcomeLabel.Text = "Bem vindo!";
            // 
            // insertEmailLabel
            // 
            insertEmailLabel.AutoSize = true;
            insertEmailLabel.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            insertEmailLabel.ForeColor = Color.FromArgb(51, 51, 76);
            insertEmailLabel.Location = new Point(62, 134);
            insertEmailLabel.Name = "insertEmailLabel";
            insertEmailLabel.Size = new Size(303, 25);
            insertEmailLabel.TabIndex = 1;
            insertEmailLabel.Text = "Insira seu e-mail abaixo:";
            // 
            // emailInputLabel
            // 
            emailInputLabel.Location = new Point(83, 192);
            emailInputLabel.Name = "emailInputLabel";
            emailInputLabel.Size = new Size(258, 23);
            emailInputLabel.TabIndex = 2;
            emailInputLabel.KeyDown += emailInputLabel_KeyDown;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.FromArgb(51, 51, 76);
            loginButton.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginButton.ForeColor = SystemColors.Control;
            loginButton.Location = new Point(141, 234);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(124, 39);
            loginButton.TabIndex = 3;
            loginButton.Text = "Entrar";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(413, 320);
            Controls.Add(loginButton);
            Controls.Add(emailInputLabel);
            Controls.Add(insertEmailLabel);
            Controls.Add(headerLogin);
            Name = "Login";
            Text = "Login";
            headerLogin.ResumeLayout(false);
            headerLogin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel headerLogin;
        private Label welcomeLabel;
        private Label insertEmailLabel;
        private TextBox emailInputLabel;
        private Button loginButton;
    }
}