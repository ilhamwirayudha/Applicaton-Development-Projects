namespace TakeHomeW14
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
            this.lb_mtch = new System.Windows.Forms.Label();
            this.lb_thome = new System.Windows.Forms.Label();
            this.lb_taway = new System.Windows.Forms.Label();
            this.lb_mdate = new System.Windows.Forms.Label();
            this.lb_team = new System.Windows.Forms.Label();
            this.lb_minute = new System.Windows.Forms.Label();
            this.lb_type = new System.Windows.Forms.Label();
            this.lb_player = new System.Windows.Forms.Label();
            this.tb_matchid = new System.Windows.Forms.TextBox();
            this.tb_minute = new System.Windows.Forms.TextBox();
            this.cb_thome = new System.Windows.Forms.ComboBox();
            this.cb_taway = new System.Windows.Forms.ComboBox();
            this.cb_team = new System.Windows.Forms.ComboBox();
            this.cb_player = new System.Windows.Forms.ComboBox();
            this.cb_type = new System.Windows.Forms.ComboBox();
            this.dtp_mdate = new System.Windows.Forms.DateTimePicker();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_insert = new System.Windows.Forms.Button();
            this.dgv_table = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_table)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_mtch
            // 
            this.lb_mtch.AutoSize = true;
            this.lb_mtch.Location = new System.Drawing.Point(27, 90);
            this.lb_mtch.Name = "lb_mtch";
            this.lb_mtch.Size = new System.Drawing.Size(103, 25);
            this.lb_mtch.TabIndex = 1;
            this.lb_mtch.Text = "Match ID:";
            // 
            // lb_thome
            // 
            this.lb_thome.AutoSize = true;
            this.lb_thome.Location = new System.Drawing.Point(27, 159);
            this.lb_thome.Name = "lb_thome";
            this.lb_thome.Size = new System.Drawing.Size(134, 25);
            this.lb_thome.TabIndex = 2;
            this.lb_thome.Text = "Team Home:";
            // 
            // lb_taway
            // 
            this.lb_taway.AutoSize = true;
            this.lb_taway.Location = new System.Drawing.Point(506, 165);
            this.lb_taway.Name = "lb_taway";
            this.lb_taway.Size = new System.Drawing.Size(130, 25);
            this.lb_taway.TabIndex = 4;
            this.lb_taway.Text = "Team Away:";
            // 
            // lb_mdate
            // 
            this.lb_mdate.AutoSize = true;
            this.lb_mdate.Location = new System.Drawing.Point(506, 96);
            this.lb_mdate.Name = "lb_mdate";
            this.lb_mdate.Size = new System.Drawing.Size(128, 25);
            this.lb_mdate.TabIndex = 3;
            this.lb_mdate.Text = "Match Date:";
            // 
            // lb_team
            // 
            this.lb_team.AutoSize = true;
            this.lb_team.Location = new System.Drawing.Point(1068, 381);
            this.lb_team.Name = "lb_team";
            this.lb_team.Size = new System.Drawing.Size(72, 25);
            this.lb_team.TabIndex = 6;
            this.lb_team.Text = "Team:";
            // 
            // lb_minute
            // 
            this.lb_minute.AutoSize = true;
            this.lb_minute.Location = new System.Drawing.Point(1068, 304);
            this.lb_minute.Name = "lb_minute";
            this.lb_minute.Size = new System.Drawing.Size(83, 25);
            this.lb_minute.TabIndex = 5;
            this.lb_minute.Text = "Minute:";
            // 
            // lb_type
            // 
            this.lb_type.AutoSize = true;
            this.lb_type.Location = new System.Drawing.Point(1068, 534);
            this.lb_type.Name = "lb_type";
            this.lb_type.Size = new System.Drawing.Size(66, 25);
            this.lb_type.TabIndex = 8;
            this.lb_type.Text = "Type:";
            // 
            // lb_player
            // 
            this.lb_player.AutoSize = true;
            this.lb_player.Location = new System.Drawing.Point(1068, 454);
            this.lb_player.Name = "lb_player";
            this.lb_player.Size = new System.Drawing.Size(79, 25);
            this.lb_player.TabIndex = 7;
            this.lb_player.Text = "Player:";
            // 
            // tb_matchid
            // 
            this.tb_matchid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_matchid.Enabled = false;
            this.tb_matchid.Location = new System.Drawing.Point(167, 92);
            this.tb_matchid.Name = "tb_matchid";
            this.tb_matchid.Size = new System.Drawing.Size(248, 31);
            this.tb_matchid.TabIndex = 9;
            // 
            // tb_minute
            // 
            this.tb_minute.Location = new System.Drawing.Point(1163, 298);
            this.tb_minute.Name = "tb_minute";
            this.tb_minute.Size = new System.Drawing.Size(248, 31);
            this.tb_minute.TabIndex = 10;
            // 
            // cb_thome
            // 
            this.cb_thome.FormattingEnabled = true;
            this.cb_thome.Location = new System.Drawing.Point(167, 151);
            this.cb_thome.Name = "cb_thome";
            this.cb_thome.Size = new System.Drawing.Size(248, 33);
            this.cb_thome.TabIndex = 11;
            this.cb_thome.SelectedIndexChanged += new System.EventHandler(this.cb_thome_SelectedIndexChanged);
            // 
            // cb_taway
            // 
            this.cb_taway.FormattingEnabled = true;
            this.cb_taway.Location = new System.Drawing.Point(653, 156);
            this.cb_taway.Name = "cb_taway";
            this.cb_taway.Size = new System.Drawing.Size(248, 33);
            this.cb_taway.TabIndex = 13;
            this.cb_taway.SelectedIndexChanged += new System.EventHandler(this.cb_taway_SelectedIndexChanged);
            // 
            // cb_team
            // 
            this.cb_team.FormattingEnabled = true;
            this.cb_team.Location = new System.Drawing.Point(1163, 373);
            this.cb_team.Name = "cb_team";
            this.cb_team.Size = new System.Drawing.Size(248, 33);
            this.cb_team.TabIndex = 14;
            this.cb_team.SelectedIndexChanged += new System.EventHandler(this.cb_team_SelectedIndexChanged);
            // 
            // cb_player
            // 
            this.cb_player.FormattingEnabled = true;
            this.cb_player.Location = new System.Drawing.Point(1163, 451);
            this.cb_player.Name = "cb_player";
            this.cb_player.Size = new System.Drawing.Size(248, 33);
            this.cb_player.TabIndex = 15;
            // 
            // cb_type
            // 
            this.cb_type.FormattingEnabled = true;
            this.cb_type.Location = new System.Drawing.Point(1163, 526);
            this.cb_type.Name = "cb_type";
            this.cb_type.Size = new System.Drawing.Size(248, 33);
            this.cb_type.TabIndex = 16;
            // 
            // dtp_mdate
            // 
            this.dtp_mdate.Location = new System.Drawing.Point(653, 92);
            this.dtp_mdate.Name = "dtp_mdate";
            this.dtp_mdate.Size = new System.Drawing.Size(360, 31);
            this.dtp_mdate.TabIndex = 17;
            this.dtp_mdate.ValueChanged += new System.EventHandler(this.dtp_mdate_ValueChanged);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(1073, 624);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(127, 48);
            this.btn_add.TabIndex = 18;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(1284, 624);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(127, 48);
            this.btn_delete.TabIndex = 19;
            this.btn_delete.Text = "Delete";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_insert
            // 
            this.btn_insert.Location = new System.Drawing.Point(1147, 715);
            this.btn_insert.Name = "btn_insert";
            this.btn_insert.Size = new System.Drawing.Size(195, 82);
            this.btn_insert.TabIndex = 20;
            this.btn_insert.Text = "Insert";
            this.btn_insert.UseVisualStyleBackColor = true;
            this.btn_insert.Click += new System.EventHandler(this.btn_insert_Click);
            // 
            // dgv_table
            // 
            this.dgv_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_table.Location = new System.Drawing.Point(20, 254);
            this.dgv_table.Name = "dgv_table";
            this.dgv_table.RowHeadersWidth = 82;
            this.dgv_table.RowTemplate.Height = 33;
            this.dgv_table.Size = new System.Drawing.Size(993, 565);
            this.dgv_table.TabIndex = 21;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1466, 847);
            this.Controls.Add(this.dgv_table);
            this.Controls.Add(this.btn_insert);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.dtp_mdate);
            this.Controls.Add(this.cb_type);
            this.Controls.Add(this.cb_player);
            this.Controls.Add(this.cb_team);
            this.Controls.Add(this.cb_taway);
            this.Controls.Add(this.cb_thome);
            this.Controls.Add(this.tb_minute);
            this.Controls.Add(this.tb_matchid);
            this.Controls.Add(this.lb_type);
            this.Controls.Add(this.lb_player);
            this.Controls.Add(this.lb_team);
            this.Controls.Add(this.lb_minute);
            this.Controls.Add(this.lb_taway);
            this.Controls.Add(this.lb_mdate);
            this.Controls.Add(this.lb_thome);
            this.Controls.Add(this.lb_mtch);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_table)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_mtch;
        private System.Windows.Forms.Label lb_thome;
        private System.Windows.Forms.Label lb_taway;
        private System.Windows.Forms.Label lb_mdate;
        private System.Windows.Forms.Label lb_team;
        private System.Windows.Forms.Label lb_minute;
        private System.Windows.Forms.Label lb_type;
        private System.Windows.Forms.Label lb_player;
        private System.Windows.Forms.TextBox tb_matchid;
        private System.Windows.Forms.TextBox tb_minute;
        private System.Windows.Forms.ComboBox cb_thome;
        private System.Windows.Forms.ComboBox cb_taway;
        private System.Windows.Forms.ComboBox cb_team;
        private System.Windows.Forms.ComboBox cb_player;
        private System.Windows.Forms.ComboBox cb_type;
        private System.Windows.Forms.DateTimePicker dtp_mdate;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_insert;
        private System.Windows.Forms.DataGridView dgv_table;
    }
}

