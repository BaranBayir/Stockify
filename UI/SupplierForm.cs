using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;
using Entities;
using Core.Exceptions;

namespace UI
{
    public class SupplierForm : Form
    {
        private SupplierService _supplierService;
        
        private DataGridView dgvSuppliers;
        private TextBox txtCompanyName, txtPhone;
        private Button btnAdd, btnUpdate, btnDelete;
        
        private Guid selectedId = Guid.Empty;

        public SupplierForm()
        {
            _supplierService = new SupplierService();
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            
            Label lblTitle = new Label { Text = "Manage Suppliers", Font = new Font("Segoe UI", 16F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
            
            Label lblComp = new Label { Text = "Company Name:", AutoSize = true, Location = new Point(20, 70) };
            txtCompanyName = new TextBox { Location = new Point(150, 67), Width = 190 };
            
            Label lblPhone = new Label { Text = "Phone:", AutoSize = true, Location = new Point(20, 105) };
            txtPhone = new TextBox { Location = new Point(150, 102), Width = 190 };
            
            btnAdd = new Button { Text = "Add", Location = new Point(20, 150), Width = 100, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button { Text = "Update", Location = new Point(130, 150), Width = 100, BackColor = Color.Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button { Text = "Delete", Location = new Point(240, 150), Width = 100, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            
            dgvSuppliers = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(600, 300),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White
            };
            dgvSuppliers.CellClick += DgvSuppliers_CellClick;
            
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblComp);
            this.Controls.Add(txtCompanyName);
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(dgvSuppliers);
        }

        private void LoadData()
        {
            dgvSuppliers.DataSource = null;
            dgvSuppliers.DataSource = _supplierService.GetAll();
            if (dgvSuppliers.Columns["ID"] != null) dgvSuppliers.Columns["ID"].Visible = false;
            ClearForm();
        }

        private void ClearForm()
        {
            txtCompanyName.Clear();
            txtPhone.Clear();
            selectedId = Guid.Empty;
        }

        private void DgvSuppliers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSuppliers.Rows[e.RowIndex];
                selectedId = (Guid)row.Cells["ID"].Value;
                txtCompanyName.Text = row.Cells["CompanyName"].Value?.ToString();
                txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString();
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var sup = new Supplier { CompanyName = txtCompanyName.Text, PhoneNumber = txtPhone.Text };
                _supplierService.Add(sup);
                LoadData();
                MessageBox.Show("Supplier added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleException(ex); }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == Guid.Empty) return;
            try
            {
                var sup = _supplierService.GetByID(selectedId);
                sup.CompanyName = txtCompanyName.Text;
                sup.PhoneNumber = txtPhone.Text;
                _supplierService.Update(sup);
                LoadData();
                MessageBox.Show("Supplier updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleException(ex); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == Guid.Empty) return;
            if (MessageBox.Show("Delete this supplier?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var sup = _supplierService.GetByID(selectedId);
                    _supplierService.Delete(sup);
                    LoadData();
                    MessageBox.Show("Supplier deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
