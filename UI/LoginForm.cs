using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;
using Core.Exceptions;

namespace UI
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private LinkLabel lnkRegister;
        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;

        private UserService _userService;

        public LoginForm()
        {
            _userService = new UserService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Stockify - Login";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            lblTitle = new Label { Text = "STOCKIFY", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(110, 20) };
            
            lblUser = new Label { Text = "Username", Location = new Point(50, 80), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(50, 105), Width = 280, Font = new Font("Segoe UI", 12F) };
            
            lblPass = new Label { Text = "Password", Location = new Point(50, 145), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(50, 170), Width = 280, Font = new Font("Segoe UI", 12F), UseSystemPasswordChar = true };

            btnLogin = new Button { Text = "LOG IN", Location = new Point(50, 220), Width = 280, Height = 40, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Cursor = Cursors.Hand };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            lnkRegister = new LinkLabel { Text = "Don't have an account? Register here.", Location = new Point(50, 270), AutoSize = true, LinkColor = Color.FromArgb(0, 122, 204), Cursor = Cursors.Hand };
            lnkRegister.LinkClicked += LnkRegister_LinkClicked;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lnkRegister);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                var user = _userService.Login(txtUsername.Text, txtPassword.Text);
                if (user != null)
                {
                    this.Hide();
                    var mainForm = new MainForm(user);
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            var registerForm = new RegisterForm();
            this.Hide();
            registerForm.FormClosed += (s, args) => this.Show();
            registerForm.Show();
        }
    }
}
