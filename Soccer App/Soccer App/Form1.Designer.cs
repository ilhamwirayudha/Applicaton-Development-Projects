namespace Soccer_App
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
            tb_teamname = new TextBox();
            tb_country = new TextBox();
            tb_city = new TextBox();
            tb_playername = new TextBox();
            tb_playerposition = new TextBox();
            tb_playernumber = new TextBox();
            cb_team = new ComboBox();
            lb_player = new ListBox();
            btn_add = new Button();
            btn_addplayer = new Button();
            btn_removeplayer = new Button();
            lb_playername = new Label();
            lb_choosecountry = new Label();
            lb_city = new Label();
            lb_playernumber = new Label();
            lb_teamname = new Label();
            lb_playerposition = new Label();
            lb_chooseteam = new Label();
            SuspendLayout();
            // 
            // tb_teamname
            // 
            tb_teamname.Location = new Point(295, 113);
            tb_teamname.Name = "tb_teamname";
            tb_teamname.Size = new Size(100, 23);
            tb_teamname.TabIndex = 0;
            // 
            // tb_country
            // 
            tb_country.Location = new Point(295, 60);
            tb_country.Name = "tb_country";
            tb_country.Size = new Size(100, 23);
            tb_country.TabIndex = 1;
            // 
            // tb_city
            // 
            tb_city.Location = new Point(295, 166);
            tb_city.Name = "tb_city";
            tb_city.Size = new Size(100, 23);
            tb_city.TabIndex = 2;
            // 
            // tb_playername
            // 
            tb_playername.Location = new Point(295, 219);
            tb_playername.Name = "tb_playername";
            tb_playername.Size = new Size(100, 23);
            tb_playername.TabIndex = 3;
            // 
            // tb_playerposition
            // 
            tb_playerposition.Location = new Point(295, 322);
            tb_playerposition.Name = "tb_playerposition";
            tb_playerposition.Size = new Size(100, 23);
            tb_playerposition.TabIndex = 4;
            // 
            // tb_playernumber
            // 
            tb_playernumber.Location = new Point(295, 270);
            tb_playernumber.Name = "tb_playernumber";
            tb_playernumber.Size = new Size(100, 23);
            tb_playernumber.TabIndex = 5;
            // 
            // cb_team
            // 
            cb_team.FormattingEnabled = true;
            cb_team.Location = new Point(295, 12);
            cb_team.Name = "cb_team";
            cb_team.Size = new Size(100, 23);
            cb_team.TabIndex = 6;
            cb_team.SelectedIndexChanged += cb_team_SelectedIndexChanged;
            // 
            // lb_player
            // 
            lb_player.FormattingEnabled = true;
            lb_player.ItemHeight = 15;
            lb_player.Location = new Point(12, 12);
            lb_player.Name = "lb_player";
            lb_player.Size = new Size(156, 424);
            lb_player.TabIndex = 7;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(174, 12);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 54);
            btn_add.TabIndex = 8;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            // 
            // btn_addplayer
            // 
            btn_addplayer.Location = new Point(174, 82);
            btn_addplayer.Name = "btn_addplayer";
            btn_addplayer.Size = new Size(94, 54);
            btn_addplayer.TabIndex = 9;
            btn_addplayer.Text = "Add Player";
            btn_addplayer.UseVisualStyleBackColor = true;
            btn_addplayer.Click += btn_addplayer_Click;
            // 
            // btn_removeplayer
            // 
            btn_removeplayer.Location = new Point(174, 149);
            btn_removeplayer.Name = "btn_removeplayer";
            btn_removeplayer.Size = new Size(94, 54);
            btn_removeplayer.TabIndex = 10;
            btn_removeplayer.Text = "Remove Player";
            btn_removeplayer.UseVisualStyleBackColor = true;
            btn_removeplayer.Click += btn_removeplayer_Click;
            // 
            // lb_playername
            // 
            lb_playername.AutoSize = true;
            lb_playername.Location = new Point(408, 222);
            lb_playername.Name = "lb_playername";
            lb_playername.Size = new Size(74, 15);
            lb_playername.TabIndex = 11;
            lb_playername.Text = "Player Name";
            // 
            // lb_choosecountry
            // 
            lb_choosecountry.AutoSize = true;
            lb_choosecountry.Location = new Point(408, 63);
            lb_choosecountry.Name = "lb_choosecountry";
            lb_choosecountry.Size = new Size(93, 15);
            lb_choosecountry.TabIndex = 12;
            lb_choosecountry.Text = "Choose Country";
            // 
            // lb_city
            // 
            lb_city.AutoSize = true;
            lb_city.Location = new Point(408, 169);
            lb_city.Name = "lb_city";
            lb_city.Size = new Size(59, 15);
            lb_city.TabIndex = 13;
            lb_city.Text = "Team City";
            // 
            // lb_playernumber
            // 
            lb_playernumber.AutoSize = true;
            lb_playernumber.Location = new Point(408, 273);
            lb_playernumber.Name = "lb_playernumber";
            lb_playernumber.Size = new Size(86, 15);
            lb_playernumber.TabIndex = 14;
            lb_playernumber.Text = "Player Number";
            // 
            // lb_teamname
            // 
            lb_teamname.AutoSize = true;
            lb_teamname.Location = new Point(408, 116);
            lb_teamname.Name = "lb_teamname";
            lb_teamname.Size = new Size(70, 15);
            lb_teamname.TabIndex = 15;
            lb_teamname.Text = "Team Name";
            // 
            // lb_playerposition
            // 
            lb_playerposition.AutoSize = true;
            lb_playerposition.Location = new Point(408, 325);
            lb_playerposition.Name = "lb_playerposition";
            lb_playerposition.Size = new Size(85, 15);
            lb_playerposition.TabIndex = 16;
            lb_playerposition.Text = "Player Position";
            // 
            // lb_chooseteam
            // 
            lb_chooseteam.AutoSize = true;
            lb_chooseteam.Location = new Point(408, 15);
            lb_chooseteam.Name = "lb_chooseteam";
            lb_chooseteam.Size = new Size(78, 15);
            lb_chooseteam.TabIndex = 17;
            lb_chooseteam.Text = "Choose Team";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lb_chooseteam);
            Controls.Add(lb_playerposition);
            Controls.Add(lb_teamname);
            Controls.Add(lb_playernumber);
            Controls.Add(lb_city);
            Controls.Add(lb_choosecountry);
            Controls.Add(lb_playername);
            Controls.Add(btn_removeplayer);
            Controls.Add(btn_addplayer);
            Controls.Add(btn_add);
            Controls.Add(lb_player);
            Controls.Add(cb_team);
            Controls.Add(tb_playernumber);
            Controls.Add(tb_playerposition);
            Controls.Add(tb_playername);
            Controls.Add(tb_city);
            Controls.Add(tb_country);
            Controls.Add(tb_teamname);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_teamname;
        private TextBox tb_country;
        private TextBox tb_city;
        private TextBox tb_playername;
        private TextBox tb_playerposition;
        private TextBox tb_playernumber;
        private ComboBox cb_team;
        private ListBox lb_player;
        private Button btn_add;
        private Button btn_addplayer;
        private Button btn_removeplayer;
        private Label lb_playername;
        private Label lb_choosecountry;
        private Label lb_city;
        private Label lb_playernumber;
        private Label lb_teamname;
        private Label lb_playerposition;
        private Label lb_chooseteam;
    }
}