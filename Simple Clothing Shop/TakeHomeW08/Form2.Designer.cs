namespace TakeHomeW08
{
    partial class Form2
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
            this.tb_totalnew = new System.Windows.Forms.TextBox();
            this.lb_totalnew = new System.Windows.Forms.Label();
            this.tb_subtotalnew = new System.Windows.Forms.TextBox();
            this.lb_subtotalnew = new System.Windows.Forms.Label();
            this.dgv_new = new System.Windows.Forms.DataGridView();
            this.btn_addnewtc = new System.Windows.Forms.Button();
            this.lb_name = new System.Windows.Forms.Label();
            this.lb_uploadimg = new System.Windows.Forms.Label();
            this.pb_newitem = new System.Windows.Forms.PictureBox();
            this.btn_upload = new System.Windows.Forms.Button();
            this.tb_nama = new System.Windows.Forms.TextBox();
            this.tb_price = new System.Windows.Forms.TextBox();
            this.lb_itemprice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_new)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_newitem)).BeginInit();
            this.SuspendLayout();
            // 
            // tb_totalnew
            // 
            this.tb_totalnew.Location = new System.Drawing.Point(1071, 627);
            this.tb_totalnew.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_totalnew.Name = "tb_totalnew";
            this.tb_totalnew.Size = new System.Drawing.Size(286, 31);
            this.tb_totalnew.TabIndex = 11;
            // 
            // lb_totalnew
            // 
            this.lb_totalnew.AutoSize = true;
            this.lb_totalnew.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_totalnew.Location = new System.Drawing.Point(855, 623);
            this.lb_totalnew.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_totalnew.Name = "lb_totalnew";
            this.lb_totalnew.Size = new System.Drawing.Size(85, 33);
            this.lb_totalnew.TabIndex = 10;
            this.lb_totalnew.Text = "Total";
            // 
            // tb_subtotalnew
            // 
            this.tb_subtotalnew.Location = new System.Drawing.Point(1071, 583);
            this.tb_subtotalnew.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_subtotalnew.Name = "tb_subtotalnew";
            this.tb_subtotalnew.Size = new System.Drawing.Size(286, 31);
            this.tb_subtotalnew.TabIndex = 9;
            // 
            // lb_subtotalnew
            // 
            this.lb_subtotalnew.AutoSize = true;
            this.lb_subtotalnew.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_subtotalnew.Location = new System.Drawing.Point(855, 580);
            this.lb_subtotalnew.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_subtotalnew.Name = "lb_subtotalnew";
            this.lb_subtotalnew.Size = new System.Drawing.Size(150, 33);
            this.lb_subtotalnew.TabIndex = 8;
            this.lb_subtotalnew.Text = "Sub-Total";
            // 
            // dgv_new
            // 
            this.dgv_new.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_new.Location = new System.Drawing.Point(717, 51);
            this.dgv_new.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgv_new.Name = "dgv_new";
            this.dgv_new.RowHeadersWidth = 51;
            this.dgv_new.RowTemplate.Height = 24;
            this.dgv_new.Size = new System.Drawing.Size(822, 497);
            this.dgv_new.TabIndex = 7;
            // 
            // btn_addnewtc
            // 
            this.btn_addnewtc.Location = new System.Drawing.Point(308, 492);
            this.btn_addnewtc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_addnewtc.Name = "btn_addnewtc";
            this.btn_addnewtc.Size = new System.Drawing.Size(146, 36);
            this.btn_addnewtc.TabIndex = 21;
            this.btn_addnewtc.Text = "add to cart";
            this.btn_addnewtc.UseVisualStyleBackColor = true;
            this.btn_addnewtc.Click += new System.EventHandler(this.btn_addnewtc_Click);
            // 
            // lb_name
            // 
            this.lb_name.AutoSize = true;
            this.lb_name.Location = new System.Drawing.Point(303, 275);
            this.lb_name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_name.Name = "lb_name";
            this.lb_name.Size = new System.Drawing.Size(114, 25);
            this.lb_name.TabIndex = 20;
            this.lb_name.Text = "Item Name";
            // 
            // lb_uploadimg
            // 
            this.lb_uploadimg.AutoSize = true;
            this.lb_uploadimg.Location = new System.Drawing.Point(303, 127);
            this.lb_uploadimg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_uploadimg.Name = "lb_uploadimg";
            this.lb_uploadimg.Size = new System.Drawing.Size(144, 25);
            this.lb_uploadimg.TabIndex = 19;
            this.lb_uploadimg.Text = "Upload Image";
            // 
            // pb_newitem
            // 
            this.pb_newitem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_newitem.Location = new System.Drawing.Point(34, 122);
            this.pb_newitem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pb_newitem.Name = "pb_newitem";
            this.pb_newitem.Size = new System.Drawing.Size(232, 406);
            this.pb_newitem.TabIndex = 18;
            this.pb_newitem.TabStop = false;
            // 
            // btn_upload
            // 
            this.btn_upload.Location = new System.Drawing.Point(452, 122);
            this.btn_upload.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_upload.Name = "btn_upload";
            this.btn_upload.Size = new System.Drawing.Size(106, 36);
            this.btn_upload.TabIndex = 22;
            this.btn_upload.Text = "Upload";
            this.btn_upload.UseVisualStyleBackColor = true;
            // 
            // tb_nama
            // 
            this.tb_nama.Location = new System.Drawing.Point(452, 270);
            this.tb_nama.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_nama.Name = "tb_nama";
            this.tb_nama.Size = new System.Drawing.Size(210, 31);
            this.tb_nama.TabIndex = 23;
            // 
            // tb_price
            // 
            this.tb_price.Location = new System.Drawing.Point(452, 331);
            this.tb_price.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_price.Name = "tb_price";
            this.tb_price.Size = new System.Drawing.Size(210, 31);
            this.tb_price.TabIndex = 25;
            this.tb_price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_price_KeyPress);
            // 
            // lb_itemprice
            // 
            this.lb_itemprice.AutoSize = true;
            this.lb_itemprice.Location = new System.Drawing.Point(303, 336);
            this.lb_itemprice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_itemprice.Name = "lb_itemprice";
            this.lb_itemprice.Size = new System.Drawing.Size(107, 25);
            this.lb_itemprice.TabIndex = 24;
            this.lb_itemprice.Text = "Item Price";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1564, 889);
            this.Controls.Add(this.tb_price);
            this.Controls.Add(this.lb_itemprice);
            this.Controls.Add(this.tb_nama);
            this.Controls.Add(this.btn_upload);
            this.Controls.Add(this.btn_addnewtc);
            this.Controls.Add(this.lb_name);
            this.Controls.Add(this.lb_uploadimg);
            this.Controls.Add(this.pb_newitem);
            this.Controls.Add(this.tb_totalnew);
            this.Controls.Add(this.lb_totalnew);
            this.Controls.Add(this.tb_subtotalnew);
            this.Controls.Add(this.lb_subtotalnew);
            this.Controls.Add(this.dgv_new);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form2";
            this.Text = "Form2";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form2_FormClosed);
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_new)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_newitem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb_totalnew;
        private System.Windows.Forms.Label lb_totalnew;
        private System.Windows.Forms.TextBox tb_subtotalnew;
        private System.Windows.Forms.Label lb_subtotalnew;
        private System.Windows.Forms.DataGridView dgv_new;
        private System.Windows.Forms.Button btn_addnewtc;
        private System.Windows.Forms.Label lb_name;
        private System.Windows.Forms.Label lb_uploadimg;
        private System.Windows.Forms.PictureBox pb_newitem;
        private System.Windows.Forms.Button btn_upload;
        private System.Windows.Forms.TextBox tb_nama;
        private System.Windows.Forms.TextBox tb_price;
        private System.Windows.Forms.Label lb_itemprice;
    }
}