using System;
using System.Drawing;
using System.Windows.Forms;
using Entities;

namespace UI
{
    public class MainForm : Form
    {
        private User _currentUser;
        
        private Panel sidePanel;
        private Panel mainPanel;
        private Label lblWelcome;
        
        private Button btnCategories;
        private Button btnSuppliers;
        private Button btnProducts;
        private Button btnLogout;
        
        public MainForm(User user)
        {
            _currentUser = user;
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Text = "Stockify - Dashboard";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            
            // Side panel
            sidePanel = new Panel();
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Width = 200;
            sidePanel.BackColor = Color.FromArgb(51, 51, 76);
            
            // Welcome label
            lblWelcome = new Label();
            lblWelcome.Text = $"Welcome, {_currentUser.Username}!";
            lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.WhiteSmoke;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(10, 20);
            sidePanel.Controls.Add(lblWelcome);
            
            // Buttons
            btnCategories = CreateMenuButton("Categories", 80);
            btnCategories.Click += (s, e) => OpenChildForm(new CategoryForm());
            
            btnSuppliers = CreateMenuButton("Suppliers", 140);
            btnSuppliers.Click += (s, e) => OpenChildForm(new SupplierForm());
            
            btnProducts = CreateMenuButton("Products", 200);
            btnProducts.Click += (s, e) => OpenChildForm(new ProductForm());
            
            btnLogout = CreateMenuButton("Logout", this.ClientSize.Height - 80);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Click += BtnLogout_Click;
            
            sidePanel.Controls.Add(btnCategories);
            sidePanel.Controls.Add(btnSuppliers);
            sidePanel.Controls.Add(btnProducts);
            sidePanel.Controls.Add(btnLogout);
            
            // Main Panel
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.WhiteSmoke;
            
            Label lblDashboard = new Label();
            lblDashboard.Text = "Dashboard";
            lblDashboard.Font = new Font("Segoe UI", 24F, FontStyle.Regular);
            lblDashboard.ForeColor = Color.Gray;
            lblDashboard.AutoSize = true;
            lblDashboard.Location = new Point(50, 50);
            mainPanel.Controls.Add(lblDashboard);
            
            this.Controls.Add(mainPanel);
            this.Controls.Add(sidePanel);
        }
        
        private Button CreateMenuButton(string text, int yPos)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(0, yPos);
            btn.Size = new Size(200, 50);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.Gainsboro;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            return btn;
        }
        
        private Form activeForm = null;
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
                
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(childForm);
            mainPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        
        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            this.Close(); // LoginForm will handle re-showing itself
        }
    }
}
