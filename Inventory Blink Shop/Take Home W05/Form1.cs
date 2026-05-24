
using System.Data;

namespace Take_Home_W05 //M. Ilham Fadhilah Wirayudha 0706022310062
{
    public partial class Form1 : Form
    {
        private DataTable dtProdukSimpan;
        private DataTable dtProdukTampil;
        private DataTable dtCategory;
        public Form1()
        {
            InitializeComponent();
            InitializeDataTables();
            PopulateComboBox();
            ToggleFilter(true);
        }

        private void InitializeDataTables()
        {
            dtProdukSimpan = new DataTable();
            dtProdukSimpan.Columns.Add("ID Product", typeof(string));
            dtProdukSimpan.Columns.Add("Nama Product", typeof(string));
            dtProdukSimpan.Columns.Add("Harga", typeof(int));
            dtProdukSimpan.Columns.Add("Stock", typeof(int));
            dtProdukSimpan.Columns.Add("ID Category", typeof(string));

            dtProdukTampil = dtProdukSimpan.Clone();

            dtCategory = new DataTable();
            dtCategory.Columns.Add("ID Category", typeof(string));
            dtCategory.Columns.Add("Nama Category", typeof(string));
        }


        private void PopulateComboBox()
        {
            cbCategory.DisplayMember = "Nama Category";
            cbCategory.ValueMember = "ID Category";
            cbCategory.DataSource = dtCategory;
        }

        private void ToggleFilter(bool enabled)
        {
            cbCategory.Enabled = enabled;
            btnFilter.Enabled = enabled;
        }

        private void UpdateDataGridViews()
        {
            dgvProduk.DataSource = dtProdukTampil;
            dgvCategory.DataSource = dtCategory;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string selectedCategory = cbCategory.SelectedValue.ToString();
            dtProdukTampil.Clear();

            foreach (DataRow row in dtProdukSimpan.Rows)
            {
                if (row["ID Category"].ToString() == selectedCategory)
                {
                    dtProdukTampil.ImportRow(row);
                }
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            ToggleFilter(false);
            dtProdukTampil.Clear();
            dtProdukSimpan.AsEnumerable().ToList().ForEach(row => dtProdukTampil.ImportRow(row));
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (dtCategory.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one category before adding a product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string idProduct = GenerateProductId(txtNamaProduct.Text);
            string idCategory = cbCategory.SelectedValue.ToString();

            if (string.IsNullOrEmpty(idProduct) || string.IsNullOrEmpty(txtNamaProduct.Text) ||
                !int.TryParse(txtHarga.Text, out int harga) || !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Please fill all fields correctly.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dtProdukSimpan.Rows.Add(idProduct, txtNamaProduct.Text, harga, stock, idCategory);
            dtProdukTampil = dtProdukSimpan.Copy();
            UpdateDataGridViews();
        }

        private string GenerateProductId(string productName)
        {
            if (string.IsNullOrEmpty(productName))
            {
                return string.Empty;
            }

            char firstChar = char.ToUpper(productName[0]);
            string prefix = firstChar.ToString();

            int maxNumber = dtProdukSimpan.AsEnumerable()
                .Where(row => row.Field<string>("ID Product").StartsWith(prefix))
                .Select(row => int.Parse(row.Field<string>("ID Product").Substring(1)))
                .DefaultIfEmpty()
                .Max();

            return prefix + (maxNumber + 1).ToString("D3");
        }
        private void dgvProduk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dgvProduk.Rows[e.RowIndex];
                txtNamaProduct.Text = selectedRow.Cells["Nama Product"].Value.ToString();
                txtHarga.Text = selectedRow.Cells["Harga"].Value.ToString();
                txtStock.Text = selectedRow.Cells["Stock"].Value.ToString();
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProduk.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataGridViewRow selectedRow = dgvProduk.SelectedRows[0];
            selectedRow.Cells["Nama Product"].Value = txtNamaProduct.Text;
            selectedRow.Cells["Harga"].Value = txtHarga.Text;
            selectedRow.Cells["Stock"].Value = txtStock.Text;

            if (txtStock.Text == "0")
            {
                string idProduct = selectedRow.Cells["ID Product"].Value.ToString();
                DataRow rowToDelete = dtProdukSimpan.AsEnumerable().FirstOrDefault(row => row.Field<string>("ID Product") == idProduct);
                if (rowToDelete != null)
                {
                    dtProdukSimpan.Rows.Remove(rowToDelete);
                }
            }
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvProduk.SelectedRows)
            {
                string idProduct = row.Cells["ID Product"].Value.ToString();
                DataRow rowToDelete = dtProdukSimpan.AsEnumerable().FirstOrDefault(row => row.Field<string>("ID Product") == idProduct);
                if (rowToDelete != null)
                {
                    dtProdukSimpan.Rows.Remove(rowToDelete);
                }
            }
        }

        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dgvCategory.Rows[e.RowIndex];
                txtCategory.Text = selectedRow.Cells["Nama Category"].Value.ToString();
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategory.Text))
            {
                MessageBox.Show("Please enter a category name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dtCategory.AsEnumerable().Any(row => row.Field<string>("Nama Category") == txtCategory.Text))
            {
                MessageBox.Show("Category name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string idCategory = GenerateCategoryId();
            dtCategory.Rows.Add(idCategory, txtCategory.Text);
            UpdateDataGridViews();
            PopulateComboBox();
            txtCategory.Clear();
        }

        private string GenerateCategoryId()
        {
            if (dtCategory.Rows.Count == 0)
            {
                return "C1";
            }

            int maxNumber = dtCategory.AsEnumerable()
                .Select(row => int.Parse(row.Field<string>("ID Category").Substring(1)))
                .Max();

            return "C" + (maxNumber + 1).ToString();
        }

        private void btnRemoveCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (DataGridViewRow row in dgvCategory.SelectedRows)
            {
                string idCategory = row.Cells["ID Category"].Value.ToString();
                DataRow[] rowsToDelete = dtProdukSimpan.Select($"[ID Category] = '{idCategory}'");
                foreach (DataRow rowToDelete in rowsToDelete)
                {
                    dtProdukSimpan.Rows.Remove(rowToDelete);
                }
                DataRow categoryRowToDelete = dtCategory.AsEnumerable().FirstOrDefault(r => r.Field<string>("ID Category") == idCategory);
                if (categoryRowToDelete != null)
                {
                    dtCategory.Rows.Remove(categoryRowToDelete);
                }
            }

            dtProdukTampil = dtProdukSimpan.Copy();
            UpdateDataGridViews();
            PopulateComboBox();
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}