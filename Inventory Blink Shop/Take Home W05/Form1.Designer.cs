namespace Take_Home_W05
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvProduk = new DataGridView();
            dgvCategory = new DataGridView();
            txtNamaProduct = new TextBox();
            txtHarga = new TextBox();
            txtStock = new TextBox();
            txtCategory = new TextBox();
            cbCategory = new ComboBox();
            btnFilter = new Button();
            btnAddProduct = new Button();
            btnAddCategory = new Button();
            btnRemoveProduct = new Button();
            btnEditProduct = new Button();
            btnRemoveCategory = new Button();
            btnAll = new Button();
            lbNamaProduct = new Label();
            lbHarga = new Label();
            lbCategory = new Label();
            lbStock = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProduk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategory).BeginInit();
            SuspendLayout();
            // 
            // dgvProduk
            // 
            dgvProduk.BackgroundColor = Color.OldLace;
            dgvProduk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduk.GridColor = SystemColors.ActiveCaptionText;
            dgvProduk.Location = new Point(33, 33);
            dgvProduk.Name = "dgvProduk";
            dgvProduk.RowHeadersWidth = 82;
            dgvProduk.RowTemplate.Height = 41;
            dgvProduk.Size = new Size(1248, 625);
            dgvProduk.TabIndex = 0;
            // 
            // dgvCategory
            // 
            dgvCategory.BackgroundColor = Color.OldLace;
            dgvCategory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategory.Location = new Point(1309, 33);
            dgvCategory.Name = "dgvCategory";
            dgvCategory.RowHeadersWidth = 82;
            dgvCategory.RowTemplate.Height = 41;
            dgvCategory.Size = new Size(706, 625);
            dgvCategory.TabIndex = 1;
            // 
            // txtNamaProduct
            // 
            txtNamaProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            txtNamaProduct.Location = new Point(33, 705);
            txtNamaProduct.Name = "txtNamaProduct";
            txtNamaProduct.Size = new Size(200, 39);
            txtNamaProduct.TabIndex = 2;
            // 
            // txtHarga
            // 
            txtHarga.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            txtHarga.Location = new Point(33, 800);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(200, 39);
            txtHarga.TabIndex = 3;
            // 
            // txtStock
            // 
            txtStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            txtStock.Location = new Point(33, 901);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(200, 39);
            txtStock.TabIndex = 4;
            // 
            // txtCategory
            // 
            txtCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            txtCategory.Location = new Point(1773, 709);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(242, 39);
            txtCategory.TabIndex = 5;
            // 
            // cbCategory
            // 
            cbCategory.AllowDrop = true;
            cbCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            cbCategory.FormattingEnabled = true;
            cbCategory.Location = new Point(33, 997);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(200, 40);
            cbCategory.TabIndex = 6;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // btnFilter
            // 
            btnFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnFilter.Location = new Point(1063, 698);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(227, 46);
            btnFilter.TabIndex = 7;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddProduct.Location = new Point(1063, 793);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(227, 46);
            btnAddProduct.TabIndex = 8;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnAddCategory
            // 
            btnAddCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddCategory.Location = new Point(1773, 792);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(242, 46);
            btnAddCategory.TabIndex = 9;
            btnAddCategory.Text = "Add Category";
            btnAddCategory.UseVisualStyleBackColor = true;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // btnRemoveProduct
            // 
            btnRemoveProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnRemoveProduct.Location = new Point(1063, 980);
            btnRemoveProduct.Name = "btnRemoveProduct";
            btnRemoveProduct.Size = new Size(227, 46);
            btnRemoveProduct.TabIndex = 10;
            btnRemoveProduct.Text = "Remove Product";
            btnRemoveProduct.UseVisualStyleBackColor = true;
            btnRemoveProduct.Click += btnRemoveProduct_Click;
            // 
            // btnEditProduct
            // 
            btnEditProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnEditProduct.Location = new Point(1063, 887);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(227, 46);
            btnEditProduct.TabIndex = 11;
            btnEditProduct.Text = "Edit Product";
            btnEditProduct.UseVisualStyleBackColor = true;
            btnEditProduct.Click += btnEditProduct_Click;
            // 
            // btnRemoveCategory
            // 
            btnRemoveCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnRemoveCategory.Location = new Point(1773, 893);
            btnRemoveCategory.Name = "btnRemoveCategory";
            btnRemoveCategory.Size = new Size(242, 46);
            btnRemoveCategory.TabIndex = 12;
            btnRemoveCategory.Text = "Remove Category";
            btnRemoveCategory.UseVisualStyleBackColor = true;
            btnRemoveCategory.Click += btnRemoveCategory_Click;
            // 
            // btnAll
            // 
            btnAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnAll.Location = new Point(819, 698);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(227, 46);
            btnAll.TabIndex = 13;
            btnAll.Text = "All";
            btnAll.UseVisualStyleBackColor = true;
            btnAll.Click += btnAll_Click;
            // 
            // lbNamaProduct
            // 
            lbNamaProduct.AutoSize = true;
            lbNamaProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbNamaProduct.Location = new Point(258, 712);
            lbNamaProduct.Name = "lbNamaProduct";
            lbNamaProduct.Size = new Size(171, 32);
            lbNamaProduct.TabIndex = 14;
            lbNamaProduct.Text = "Nama Produk";
            // 
            // lbHarga
            // 
            lbHarga.AutoSize = true;
            lbHarga.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbHarga.Location = new Point(258, 807);
            lbHarga.Name = "lbHarga";
            lbHarga.Size = new Size(83, 32);
            lbHarga.TabIndex = 15;
            lbHarga.Text = "Harga";
            // 
            // lbCategory
            // 
            lbCategory.AutoSize = true;
            lbCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbCategory.Location = new Point(258, 1005);
            lbCategory.Name = "lbCategory";
            lbCategory.Size = new Size(118, 32);
            lbCategory.TabIndex = 17;
            lbCategory.Text = "Category";
            // 
            // lbStock
            // 
            lbStock.AutoSize = true;
            lbStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbStock.Location = new Point(258, 906);
            lbStock.Name = "lbStock";
            lbStock.Size = new Size(63, 32);
            lbStock.TabIndex = 16;
            lbStock.Text = "Stok";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumSeaGreen;
            ClientSize = new Size(2045, 1375);
            Controls.Add(lbCategory);
            Controls.Add(lbStock);
            Controls.Add(lbHarga);
            Controls.Add(lbNamaProduct);
            Controls.Add(btnAll);
            Controls.Add(btnRemoveCategory);
            Controls.Add(btnEditProduct);
            Controls.Add(btnRemoveProduct);
            Controls.Add(btnAddCategory);
            Controls.Add(btnAddProduct);
            Controls.Add(btnFilter);
            Controls.Add(cbCategory);
            Controls.Add(txtCategory);
            Controls.Add(txtStock);
            Controls.Add(txtHarga);
            Controls.Add(txtNamaProduct);
            Controls.Add(dgvCategory);
            Controls.Add(dgvProduk);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProduk).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProduk;
        private DataGridView dgvCategory;
        private TextBox txtNamaProduct;
        private TextBox txtHarga;
        private TextBox txtStock;
        private TextBox txtCategory;
        private ComboBox cbCategory;
        private Button btnFilter;
        private Button btnAddProduct;
        private Button btnAddCategory;
        private Button btnRemoveProduct;
        private Button btnEditProduct;
        private Button btnRemoveCategory;
        private Button btnAll;
        private Label lbNamaProduct;
        private Label lbHarga;
        private Label lbCategory;
        private Label lbStock;
    }
}