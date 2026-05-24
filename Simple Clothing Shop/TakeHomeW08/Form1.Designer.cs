namespace TakeHomeW08
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ms_menu = new System.Windows.Forms.MenuStrip();
            this.tsmi_topwear = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_bottomwear = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmni_aksesoris = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_others = new System.Windows.Forms.ToolStripMenuItem();
            this.dgv_current = new System.Windows.Forms.DataGridView();
            this.lb_subtotal = new System.Windows.Forms.Label();
            this.tb_subtotal = new System.Windows.Forms.TextBox();
            this.tb_total = new System.Windows.Forms.TextBox();
            this.lb_total = new System.Windows.Forms.Label();
            this.lb_item1 = new System.Windows.Forms.Label();
            this.lb_price1 = new System.Windows.Forms.Label();
            this.lb_price2 = new System.Windows.Forms.Label();
            this.lb_nama2 = new System.Windows.Forms.Label();
            this.lb_harga3 = new System.Windows.Forms.Label();
            this.lb_name3 = new System.Windows.Forms.Label();
            this.btn_addcart1 = new System.Windows.Forms.Button();
            this.btn_addcart2 = new System.Windows.Forms.Button();
            this.btn_addcart3 = new System.Windows.Forms.Button();
            this.pb_item3 = new System.Windows.Forms.PictureBox();
            this.pb_item2 = new System.Windows.Forms.PictureBox();
            this.pb_item1 = new System.Windows.Forms.PictureBox();
            this.ms_menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_current)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_item3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_item2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_item1)).BeginInit();
            this.SuspendLayout();
            // 
            // ms_menu
            // 
            this.ms_menu.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.ms_menu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ms_menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmi_topwear,
            this.tsmi_bottomwear,
            this.tsmni_aksesoris,
            this.tsmi_others});
            this.ms_menu.Location = new System.Drawing.Point(0, 0);
            this.ms_menu.Name = "ms_menu";
            this.ms_menu.Padding = new System.Windows.Forms.Padding(9, 3, 0, 3);
            this.ms_menu.Size = new System.Drawing.Size(1599, 42);
            this.ms_menu.TabIndex = 0;
            this.ms_menu.Text = "menuStrip1";
            // 
            // tsmi_topwear
            // 
            this.tsmi_topwear.Name = "tsmi_topwear";
            this.tsmi_topwear.Size = new System.Drawing.Size(134, 36);
            this.tsmi_topwear.Text = "Top Wear";
            this.tsmi_topwear.Click += new System.EventHandler(this.tsmi_topwear_Click);
            // 
            // tsmi_bottomwear
            // 
            this.tsmi_bottomwear.Name = "tsmi_bottomwear";
            this.tsmi_bottomwear.Size = new System.Drawing.Size(174, 36);
            this.tsmi_bottomwear.Text = "Buttom Wear";
            this.tsmi_bottomwear.Click += new System.EventHandler(this.tsmi_bottomwear_Click);
            // 
            // tsmni_aksesoris
            // 
            this.tsmni_aksesoris.Name = "tsmni_aksesoris";
            this.tsmni_aksesoris.Size = new System.Drawing.Size(155, 36);
            this.tsmni_aksesoris.Text = "Accessories";
            this.tsmni_aksesoris.Click += new System.EventHandler(this.tsmni_aksesoris_Click);
            // 
            // tsmi_others
            // 
            this.tsmi_others.Name = "tsmi_others";
            this.tsmi_others.Size = new System.Drawing.Size(105, 36);
            this.tsmi_others.Text = "Others";
            this.tsmi_others.Click += new System.EventHandler(this.tsmi_others_Click);
            // 
            // dgv_current
            // 
            this.dgv_current.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_current.Location = new System.Drawing.Point(784, 72);
            this.dgv_current.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgv_current.Name = "dgv_current";
            this.dgv_current.RowHeadersWidth = 51;
            this.dgv_current.RowTemplate.Height = 24;
            this.dgv_current.Size = new System.Drawing.Size(802, 497);
            this.dgv_current.TabIndex = 2;
            // 
            // lb_subtotal
            // 
            this.lb_subtotal.AutoSize = true;
            this.lb_subtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_subtotal.Location = new System.Drawing.Point(924, 613);
            this.lb_subtotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_subtotal.Name = "lb_subtotal";
            this.lb_subtotal.Size = new System.Drawing.Size(150, 33);
            this.lb_subtotal.TabIndex = 3;
            this.lb_subtotal.Text = "Sub-Total";
            // 
            // tb_subtotal
            // 
            this.tb_subtotal.Location = new System.Drawing.Point(1140, 616);
            this.tb_subtotal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_subtotal.Name = "tb_subtotal";
            this.tb_subtotal.Size = new System.Drawing.Size(286, 31);
            this.tb_subtotal.TabIndex = 4;
            // 
            // tb_total
            // 
            this.tb_total.Location = new System.Drawing.Point(1140, 660);
            this.tb_total.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_total.Name = "tb_total";
            this.tb_total.Size = new System.Drawing.Size(286, 31);
            this.tb_total.TabIndex = 6;
            // 
            // lb_total
            // 
            this.lb_total.AutoSize = true;
            this.lb_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_total.Location = new System.Drawing.Point(924, 656);
            this.lb_total.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_total.Name = "lb_total";
            this.lb_total.Size = new System.Drawing.Size(85, 33);
            this.lb_total.TabIndex = 5;
            this.lb_total.Text = "Total";
            // 
            // lb_item1
            // 
            this.lb_item1.AutoSize = true;
            this.lb_item1.Location = new System.Drawing.Point(14, 478);
            this.lb_item1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_item1.Name = "lb_item1";
            this.lb_item1.Size = new System.Drawing.Size(65, 25);
            this.lb_item1.TabIndex = 9;
            this.lb_item1.Text = "nama";
            this.lb_item1.Visible = false;
            // 
            // lb_price1
            // 
            this.lb_price1.AutoSize = true;
            this.lb_price1.Location = new System.Drawing.Point(14, 503);
            this.lb_price1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_price1.Name = "lb_price1";
            this.lb_price1.Size = new System.Drawing.Size(67, 25);
            this.lb_price1.TabIndex = 10;
            this.lb_price1.Text = "harga";
            this.lb_price1.Visible = false;
            // 
            // lb_price2
            // 
            this.lb_price2.AutoSize = true;
            this.lb_price2.Location = new System.Drawing.Point(255, 503);
            this.lb_price2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_price2.Name = "lb_price2";
            this.lb_price2.Size = new System.Drawing.Size(67, 25);
            this.lb_price2.TabIndex = 12;
            this.lb_price2.Text = "harga";
            this.lb_price2.Visible = false;
            // 
            // lb_nama2
            // 
            this.lb_nama2.AutoSize = true;
            this.lb_nama2.Location = new System.Drawing.Point(255, 478);
            this.lb_nama2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_nama2.Name = "lb_nama2";
            this.lb_nama2.Size = new System.Drawing.Size(65, 25);
            this.lb_nama2.TabIndex = 11;
            this.lb_nama2.Text = "nama";
            this.lb_nama2.Visible = false;
            // 
            // lb_harga3
            // 
            this.lb_harga3.AutoSize = true;
            this.lb_harga3.Location = new System.Drawing.Point(496, 503);
            this.lb_harga3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_harga3.Name = "lb_harga3";
            this.lb_harga3.Size = new System.Drawing.Size(67, 25);
            this.lb_harga3.TabIndex = 14;
            this.lb_harga3.Text = "harga";
            this.lb_harga3.Visible = false;
            // 
            // lb_name3
            // 
            this.lb_name3.AutoSize = true;
            this.lb_name3.Location = new System.Drawing.Point(501, 478);
            this.lb_name3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_name3.Name = "lb_name3";
            this.lb_name3.Size = new System.Drawing.Size(65, 25);
            this.lb_name3.TabIndex = 13;
            this.lb_name3.Text = "nama";
            this.lb_name3.Visible = false;
            // 
            // btn_addcart1
            // 
            this.btn_addcart1.Location = new System.Drawing.Point(18, 533);
            this.btn_addcart1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_addcart1.Name = "btn_addcart1";
            this.btn_addcart1.Size = new System.Drawing.Size(146, 36);
            this.btn_addcart1.TabIndex = 15;
            this.btn_addcart1.Text = "add to cart";
            this.btn_addcart1.UseVisualStyleBackColor = true;
            this.btn_addcart1.Visible = false;
            this.btn_addcart1.Click += new System.EventHandler(this.btn_addcart1_Click);
            // 
            // btn_addcart2
            // 
            this.btn_addcart2.Location = new System.Drawing.Point(260, 533);
            this.btn_addcart2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_addcart2.Name = "btn_addcart2";
            this.btn_addcart2.Size = new System.Drawing.Size(146, 36);
            this.btn_addcart2.TabIndex = 16;
            this.btn_addcart2.Text = "add to cart";
            this.btn_addcart2.UseVisualStyleBackColor = true;
            this.btn_addcart2.Visible = false;
            this.btn_addcart2.Click += new System.EventHandler(this.btn_addcart2_Click);
            // 
            // btn_addcart3
            // 
            this.btn_addcart3.Location = new System.Drawing.Point(501, 533);
            this.btn_addcart3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_addcart3.Name = "btn_addcart3";
            this.btn_addcart3.Size = new System.Drawing.Size(146, 36);
            this.btn_addcart3.TabIndex = 17;
            this.btn_addcart3.Text = "add to cart";
            this.btn_addcart3.UseVisualStyleBackColor = true;
            this.btn_addcart3.Visible = false;
            this.btn_addcart3.Click += new System.EventHandler(this.btn_addcart3_Click);
            // 
            // pb_item3
            // 
            this.pb_item3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_item3.Location = new System.Drawing.Point(501, 67);
            this.pb_item3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pb_item3.Name = "pb_item3";
            this.pb_item3.Size = new System.Drawing.Size(232, 406);
            this.pb_item3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_item3.TabIndex = 8;
            this.pb_item3.TabStop = false;
            this.pb_item3.Visible = false;
            // 
            // pb_item2
            // 
            this.pb_item2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_item2.Location = new System.Drawing.Point(260, 67);
            this.pb_item2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pb_item2.Name = "pb_item2";
            this.pb_item2.Size = new System.Drawing.Size(232, 406);
            this.pb_item2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pb_item2.TabIndex = 7;
            this.pb_item2.TabStop = false;
            this.pb_item2.Visible = false;
            // 
            // pb_item1
            // 
            this.pb_item1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_item1.Location = new System.Drawing.Point(18, 67);
            this.pb_item1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pb_item1.Name = "pb_item1";
            this.pb_item1.Size = new System.Drawing.Size(232, 406);
            this.pb_item1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pb_item1.TabIndex = 1;
            this.pb_item1.TabStop = false;
            this.pb_item1.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1599, 755);
            this.Controls.Add(this.btn_addcart3);
            this.Controls.Add(this.btn_addcart2);
            this.Controls.Add(this.btn_addcart1);
            this.Controls.Add(this.lb_harga3);
            this.Controls.Add(this.lb_name3);
            this.Controls.Add(this.lb_price2);
            this.Controls.Add(this.lb_nama2);
            this.Controls.Add(this.lb_price1);
            this.Controls.Add(this.lb_item1);
            this.Controls.Add(this.pb_item3);
            this.Controls.Add(this.pb_item2);
            this.Controls.Add(this.tb_total);
            this.Controls.Add(this.lb_total);
            this.Controls.Add(this.tb_subtotal);
            this.Controls.Add(this.lb_subtotal);
            this.Controls.Add(this.dgv_current);
            this.Controls.Add(this.pb_item1);
            this.Controls.Add(this.ms_menu);
            this.MainMenuStrip = this.ms_menu;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ms_menu.ResumeLayout(false);
            this.ms_menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_current)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_item3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_item2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_item1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip ms_menu;
        private System.Windows.Forms.ToolStripMenuItem tsmi_topwear;
        private System.Windows.Forms.ToolStripMenuItem tsmi_bottomwear;
        private System.Windows.Forms.ToolStripMenuItem tsmni_aksesoris;
        private System.Windows.Forms.ToolStripMenuItem tsmi_others;
        private System.Windows.Forms.PictureBox pb_item1;
        private System.Windows.Forms.DataGridView dgv_current;
        private System.Windows.Forms.Label lb_subtotal;
        private System.Windows.Forms.TextBox tb_subtotal;
        private System.Windows.Forms.TextBox tb_total;
        private System.Windows.Forms.Label lb_total;
        private System.Windows.Forms.PictureBox pb_item2;
        private System.Windows.Forms.PictureBox pb_item3;
        private System.Windows.Forms.Label lb_item1;
        private System.Windows.Forms.Label lb_price1;
        private System.Windows.Forms.Label lb_price2;
        private System.Windows.Forms.Label lb_nama2;
        private System.Windows.Forms.Label lb_harga3;
        private System.Windows.Forms.Label lb_name3;
        private System.Windows.Forms.Button btn_addcart1;
        private System.Windows.Forms.Button btn_addcart2;
        private System.Windows.Forms.Button btn_addcart3;
    }
}

