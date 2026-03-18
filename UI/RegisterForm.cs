using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;
using Core.Exceptions;

namespace UI
{
    public class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnRegister;
        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;

        private UserService _userService;

        public RegisterForm()
        {
            _userService = new UserService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Stockify - Register";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            lblTitle = new Label { Text = "REGISTER", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(130, 20) };
            
            lblUser = new Label { Text = "Username", Location = new Point(50, 80), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(50, 105), Width = 280, Font = new Font("Segoe UI", 12F) };
            
            lblPass = new Label { Text = "Password (min 8 chars)", Location = new Point(50, 145), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(50, 170), Width = 280, Font = new Font("Segoe UI", 12F), UseSystemPasswordChar = true };

            btnRegister = new Button { Text = "REGISTER", Location = new Point(50, 220), Width = 280, Height = 40, FlatStyle = FlatStyle.Flat, BackColor = Color.ForestGreen, ForeColor = Color.White, Cursor = Cursors.Hand };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnRegister);
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            try
            {
                _userService.Register(txtUsername.Text, txtPassword.Text);
                MessageBox.Show("Registration successful. You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DuplicateRecordException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
