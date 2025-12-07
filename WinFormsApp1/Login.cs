using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;

namespace SequorFrontend
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void emailInputLabel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.LoadActionScreen();
            }
        }

        private async void LoadActionScreen()
        {
            string email = emailInputLabel.Text;
            if (!email.EndsWith("@gmail.com"))
            {
                Generic.ShowErrorBox("Este email é inválido!");
                emailInputLabel.Clear();
                return;
            }

            Production production = new(email);
            this.Hide();
            production.Show();

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            this.LoadActionScreen();
        }

    }
}
