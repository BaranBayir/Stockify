using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;
using Entities;
using Core.Exceptions;

namespace UI
{
    public class CategoryForm : Form
    {
        private CategoryService _categoryService;
        
        private DataGridView dgvCategories;
        private TextBox txtCategoryName;
        private Button btnAdd, btnUpdate, btnDelete;
        
        private Guid selectedId = Guid.Empty;

        public CategoryForm()
        {
            _categoryService = new CategoryService();
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            
            Label lblTitle = new Label { Text = "Manage Categories", Font = new Font("Segoe UI", 16F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            
            Label lblName = new Label { Text = "Category Name:", AutoSize = true, Location = new Point(20, 70) };
            txtCategoryName = new TextBox { Location = new Point(140, 67), Width = 200 };
            
            btnAdd = new Button { Text = "Add", Location = new Point(20, 110), Width = 100, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button { Text = "Update", Location = new Point(130, 110), Width = 100, BackColor = Color.Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button { Text = "Delete", Location = new Point(240, 110), Width = 100, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            
            dgvCategories = new DataGridView
            {
                Location = new Point(20, 160),
                Size = new Size(500, 300),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White
            };
            dgvCategories.CellClick += DgvCategories_CellClick;
            
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtCategoryName);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(dgvCategories);
        }

        private void LoadData()
        {
            dgvCategories.DataSource = _categoryService.GetAll();
            if (dgvCategories.Columns["ID"] != null) dgvCategories.Columns["ID"].Visible = false;
            ClearForm();
        }

        private void ClearForm()
        {
            txtCategoryName.Clear();
            selectedId = Guid.Empty;
        }

        private void DgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvCategories.Rows[e.RowIndex];
                selectedId = (Guid)row.Cells["ID"].Value;
                txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var cat = new Category { CategoryName = txtCategoryName.Text };
                _categoryService.Add(cat);
                LoadData();
                MessageBox.Show("Category added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleException(ex); }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == Guid.Empty) return;
            try
            {
                var cat = _categoryService.GetByID(selectedId);
                cat.CategoryName = txtCategoryName.Text;
                _categoryService.Update(cat);
                LoadData();
                MessageBox.Show("Category updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleException(ex); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == Guid.Empty) return;
            if (MessageBox.Show("Are you sure you want to delete this class?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var cat = _categoryService.GetByID(selectedId);
                    _categoryService.Delete(cat);
                    LoadData();
                    MessageBox.Show("Category deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { HandleException(ex); }
            }
        }

        private void HandleException(Exception ex)
        {
            if (ex is ValidationException || ex is DuplicateRecordException || ex is InvalidIdException || ex is RecordNotFoundException)
            {
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
