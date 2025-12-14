using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LMSCanhan
{
    public partial class LoginForm : Form
    {
        public string Username { get; private set; }
        public bool IsLoginSuccess { get; private set; } = false;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập", "Lỗi");
                return;
            }

            // simple auth
            Username = username;
            IsLoginSuccess = true;
            this.Close(); 
        }
    }
}
