using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace LESSON_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
           
            this.IsMdiContainer = true;
            InitializeGrid();
            WireEvents();
        }

    
        private void openPOSCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new Form() { Text = "POS Cashier", Width = 800, Height = 500 };
            f.MdiParent = this;
            f.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dr = MessageBox.Show("Logout and close application?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes) Application.Exit();
        }

        private void openPOSAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new Form() { Text = "POS Administrator", Width = 700, Height = 500 };
            f.MdiParent = this;
            f.Show();
        }

        private void openUserAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new Form() { Text = "User Accounts", Width = 600, Height = 400 };
            f.MdiParent = this;
            f.Show();
        }

        private void openPayrollToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new Form() { Text = "Payroll", Width = 700, Height = 450 };
            f.MdiParent = this;
            f.Show();
        }

        private void openEmployeeInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new Form() { Text = "Employee Information", Width = 700, Height = 450 };
            f.MdiParent = this;
            f.Show();
        }

        private void openReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new Form() { Text = "Reports", Width = 800, Height = 600 };
            f.MdiParent = this;
            f.Show();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void InitializeGrid()
        {
            
            dataGridViewItems.Columns.Clear();
            dataGridViewItems.Columns.Add("Product", "Product");
            var qtyCol = new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Quantity" };
            dataGridViewItems.Columns.Add(qtyCol);
            var priceCol = new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price" };
            dataGridViewItems.Columns.Add(priceCol);
            var totalCol = new DataGridViewTextBoxColumn { Name = "LineTotal", HeaderText = "Line Total", ReadOnly = true };
            dataGridViewItems.Columns.Add(totalCol);

            dataGridViewItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewItems.MultiSelect = false;
            dataGridViewItems.AllowUserToAddRows = false;
        }

        private void WireEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnRemove.Click += BtnRemove_Click;
            btnCheckout.Click += BtnCheckout_Click;
            txtQuantity.TextChanged += (s, e) => UpdateLineTotal();
            txtPrice.TextChanged += (s, e) => UpdateLineTotal();
            dataGridViewItems.SelectionChanged += DataGridViewItems_SelectionChanged;
            UpdateRemoveButton();
            UpdateStatus();
        }

        private void DataGridViewItems_SelectionChanged(object sender, EventArgs e)
        {
            UpdateRemoveButton();
        }

        private void UpdateRemoveButton()
        {
            btnRemove.Enabled = dataGridViewItems.SelectedRows.Count > 0;
        }

        private void UpdateLineTotal()
        {
            decimal qty = 0m, price = 0m;
            Decimal.TryParse(txtQuantity.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out qty);
            Decimal.TryParse(txtPrice.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out price);
            txtTotal.Text = (qty * price).ToString("0.00", CultureInfo.InvariantCulture);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var product = txtProduct.Text.Trim();
            if (string.IsNullOrEmpty(product))
            {
                MessageBox.Show("Please enter a product name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProduct.Focus();
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity (number > 0).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price (number >= 0).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            var lineTotal = qty * price;
            dataGridViewItems.Rows.Add(product, qty.ToString(CultureInfo.InvariantCulture), price.ToString("0.00", CultureInfo.InvariantCulture), lineTotal.ToString("0.00", CultureInfo.InvariantCulture));
            UpdateStatus();
       
            txtProduct.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            txtTotal.Clear();
            txtProduct.Focus();
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridViewItems.SelectedRows.Count == 0) return;
            foreach (DataGridViewRow row in dataGridViewItems.SelectedRows)
            {
                if (!row.IsNewRow)
                    dataGridViewItems.Rows.Remove(row);
            }
            UpdateStatus();
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            var total = GetGrandTotal();
            if (total == 0m)
            {
                MessageBox.Show("No items to checkout.", "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var msg = $"Total amount: {total.ToString("0.00", CultureInfo.InvariantCulture)}\nProceed to checkout?";
            var dr = MessageBox.Show(msg, "Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
              
                dataGridViewItems.Rows.Clear();
                UpdateStatus();
                MessageBox.Show("Checkout complete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private decimal GetGrandTotal()
        {
            decimal sum = 0m;
            foreach (DataGridViewRow row in dataGridViewItems.Rows)
            {
                if (row.IsNewRow) continue;
                var cell = row.Cells[3]?.Value;
                if (cell == null) continue;
                if (decimal.TryParse(cell.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
                    sum += val;
            }
            return sum;
        }

        private void UpdateStatus()
        {
            var count = dataGridViewItems.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);
            var total = GetGrandTotal();
            toolStripStatusLabel1.Text = $"Items: {count}    Total: {total.ToString("0.00", CultureInfo.InvariantCulture)}";
            UpdateRemoveButton();
        }
    }
}
