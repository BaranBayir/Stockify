using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;
using Entities;
using Core.Exceptions;

namespace UI
{
    public class ProductForm : Form
    {
        private ProductService _productService;
        private CategoryService _categoryService;
        private SupplierService _supplierService;
        
        private DataGridView dgvProducts;
        private TextBox txtName;
        private NumericUpDown numPrice, numStock;
        private ComboBox cmbCategory, cmbSupplier;
        private Button btnAdd, btnUpdate, btnDelete;
        
        private Guid selectedId = Guid.Empty;

        public ProductForm()
        {
            _productService = new ProductService();
            _categoryService = new CategoryService();
            _supplierService = new SupplierService();
            
            InitializeComponent();
            LoadDropdowns();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            
            Label lblTitle = new Label { Text = "Manage Products", Font = new Font("Segoe UI", 16F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            
            Label lblName = new Label { Text = "Product Name:", AutoSize = true, Location = new Point(20, 70) };
            txtName = new TextBox { Location = new Point(140, 67), Width = 150 };
            
            Label lblPrice = new Label { Text = "Price:", AutoSize = true, Location = new Point(310, 70) };
            numPrice = new NumericUpDown { Location = new Point(370, 67), Width = 90, DecimalPlaces = 2, Maximum = 1000000 };
            
            Label lblStock = new Label { Text = "Stock:", AutoSize = true, Location = new Point(480, 70) };
            numStock = new NumericUpDown { Location = new Point(540, 67), Width = 90, Maximum = 100000 };

            Label lblCat = new Label { Text = "Category:", AutoSize = true, Location = new Point(20, 110) };
            cmbCategory = new ComboBox { Location = new Point(140, 107), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            
            Label lblSup = new Label { Text = "Supplier:", AutoSize = true, Location = new Point(310, 110) };
            cmbSupplier = new ComboBox { Location = new Point(380, 107), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            
            btnAdd = new Button { Text = "Add", Location = new Point(20, 160), Width = 100, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button { Text = "Update", Location = new Point(130, 160), Width = 100, BackColor = Color.Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button { Text = "Delete", Location = new Point(240, 160), Width = 100, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            
            dgvProducts = new DataGridView
            {
                Location = new Point(20, 210),
                Size = new Size(700, 300),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White
            };
            dgvProducts.CellClick += DgvProducts_CellClick;
            
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(numPrice);
            this.Controls.Add(lblStock);
            this.Controls.Add(numStock);
            this.Controls.Add(lblCat);
            this.Controls.Add(cmbCategory);
            this.Controls.Add(lblSup);
            this.Controls.Add(cmbSupplier);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(dgvProducts);
        }

        private void LoadDropdowns()
        {
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "ID";
            cmbCategory.DataSource = _categoryService.GetAll();
            
            cmbSupplier.DisplayMember = "CompanyName";
            cmbSupplier.ValueMember = "ID";
            cmbSupplier.DataSource = _supplierService.GetAll();
        }

        private void LoadData()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = _productService.GetAll();
            if (dgvProducts.Columns["ID"] != null) dgvProducts.Columns["ID"].Visible = false;
            if (dgvProducts.Columns["CategoryID"] != null) dgvProducts.Columns["CategoryID"].Visible = false;
            if (dgvProducts.Columns["SupplierID"] != null) dgvProducts.Columns["SupplierID"].Visible = false;
            ClearForm();
            LoadDropdowns(); // refresh if new ones were added
        }

        private void ClearForm()
        {
            txtName.Clear();
            numPrice.Value = 0;
            numStock.Value = 0;
            if(cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            if(cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
            selectedId = Guid.Empty;
        }

        private void DgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProducts.Rows[e.RowIndex];
                Helpers.SetProductFromRow(row, out selectedId, txtName, numPrice, numStock, cmbCategory, cmbSupplier);
            }
        }
        
        static class Helpers 
        {
            internal static void SetProductFromRow(DataGridViewRow row, out Guid selectedId, TextBox txtName, NumericUpDown numPrice, NumericUpDown numStock, ComboBox cmbCategory, ComboBox cmbSupplier)
            {
                selectedId = (Guid)row.Cells["ID"].Value;
                txtName.Text = row.Cells["Name"].Value?.ToString();
                numPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
                numStock.Value = Convert.ToDecimal(row.Cells["StockQuantity"].Value);
                if (row.Cells["CategoryID"].Value != null)
                   cmbCategory.SelectedValue = row.Cells["CategoryID"].Value;
                if (row.Cells["SupplierID"].Value != null)
                   cmbSupplier.SelectedValue = row.Cells["SupplierID"].Value;
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var p = new Product 
                { 
                    Name = txtName.Text,
                    Price = numPrice.Value,
                    StockQuantity = (int)numStock.Value,
                    CategoryID = (Guid)(cmbCategory.SelectedValue ?? Guid.Empty),
                    SupplierID = (Guid)(cmbSupplier.SelectedValue ?? Guid.Empty)
                };
                
                _productService.Add(p);
                LoadData();
                MessageBox.Show("Product added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleException(ex); }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == Guid.Empty) return;
            try
            {
                var p = new Product { ID = selectedId };
                var existing = _productService.GetByID(p);
                existing.Name = txtName.Text;
                existing.Price = numPrice.Value;
                existing.StockQuantity = (int)numStock.Value;
                existing.CategoryID = (Guid)(cmbCategory.SelectedValue ?? Guid.Empty);
                existing.SupplierID = (Guid)(cmbSupplier.SelectedValue ?? Guid.Empty);
                
                _productService.Update(existing);
                LoadData();
                MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleException(ex); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == Guid.Empty) return;
            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var p = new Product { ID = selectedId };
                    _productService.Delete(p);
                    LoadData();
                    MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
