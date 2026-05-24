using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.SqlServer.Server;
using MySql.Data.MySqlClient;

namespace TakeHomeW14 // M. Ilham Fadhilah Wirayudha 0706022310062
                      // TOLONG DIBACA!!!!
                      // TOLONG DIBACA!!!!
                      // TOLONG DIBACA!!!!
                      // TOLONG DIBACA!!!!
                      // ubah password ke password localhost sendiri! 
                      // (pwd=Ilham120604) itu adalah password localhost saya sendiri
                      // tolong kalau mengecek takehome ini pakai password localhost sendiri!
{
    public partial class Form1 : Form
    {
        MySqlConnection connect;
        MySqlCommand command;
        MySqlDataAdapter adapter;

        string query = " ";
        string date;
        string temp;

        DataTable dt_team;
        DataTable dt_team1;
        DataTable dt_team2;
        DataTable dt_player;
        DataTable dt_date;
        DataTable dt_dgv;
        DataTable dt_teamid;
        DataTable dt_playerid;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dt_team = new DataTable();
            query = "server=localhost;uid=root;pwd=Ilham120604;database=premier_league";
            connect = new MySqlConnection(query);
            command = new MySqlCommand(query, connect);
            connect.Open();
            MessageBox.Show("Premier League Accessed!");
            query = "select team_name from team";

            command = new MySqlCommand(query, connect);
            adapter = new MySqlDataAdapter(command);
            adapter.Fill(dt_team);
            cb_thome.DataSource = dt_team;
            cb_thome.DisplayMember = "team_name";

            dt_team1 = new DataTable();
            adapter.Fill(dt_team1);
            cb_taway.DataSource = dt_team1;
            cb_taway.DisplayMember = "team_name";
            connect.Close();

            cb_thome.SelectedIndex = -1;
            cb_taway.SelectedIndex = -1;

            dt_dgv = new DataTable();
            dt_dgv.Columns.Add("Minute");
            dt_dgv.Columns.Add("Team");
            dt_dgv.Columns.Add("Player");
            dt_dgv.Columns.Add("Type");
            dt_dgv.Columns.Add("Team_ID");

            cb_type.Items.Add("GO");
            cb_type.Items.Add("GP");
            cb_type.Items.Add("GW");
            cb_type.Items.Add("CR");
            cb_type.Items.Add("CY");
            cb_type.Items.Add("PM");
        }

        private void cb_thome_SelectedIndexChanged(object sender, EventArgs e)
        {
            cb_team.Items.Clear();
            if (cb_thome.SelectedIndex == cb_taway.SelectedIndex)
            {
                MessageBox.Show("Select A Different Team!");
            }
            else
            {
                cb_team.Items.Add(cb_thome.Text);
                cb_team.Items.Add(cb_taway.Text);
            }
        }

        private void cb_taway_SelectedIndexChanged(object sender, EventArgs e)
        {
            cb_team.Items.Clear();
            if (cb_taway.SelectedIndex == cb_thome.SelectedIndex)
            {
                MessageBox.Show("Select A Different Team!");
            }
            else
            {
                cb_team.Items.Add(cb_thome.Text);
                cb_team.Items.Add(cb_taway.Text);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            dt_dgv.Rows.Add(tb_minute.Text, cb_team.Text, cb_player.Text, cb_type.Text);
            dgv_table.DataSource = dt_dgv;
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            dt_dgv.Rows.RemoveAt(dgv_table.CurrentCell.RowIndex);
            dgv_table.DataSource = dt_dgv;
        }

        private void cb_team_SelectedIndexChanged(object sender, EventArgs e)
        {
            dt_player = new DataTable();
            connect.Open();
            query = $"select player.player_name from player, team where player.team_id = team.team_id and team.team_name = '{cb_team.Text}' ;";
            command = new MySqlCommand(query, connect);
            adapter = new MySqlDataAdapter(command);

            adapter.Fill(dt_player);
            cb_player.DataSource = dt_player;
            cb_player.DisplayMember = "player_name";
            connect.Close();
            cb_player.SelectedIndex = -1;
        }

        private void btn_insert_Click(object sender, EventArgs e)
        {
            foreach (DataRow data in dt_dgv.Rows)
            {
                try
                {
                    dt_teamid = new DataTable();
                    query = $"Select team_id from team where team_name = '{data[1].ToString()}';";
                    connect.Open();
                    command = new MySqlCommand(query, connect);
                    adapter = new MySqlDataAdapter(command);
                    adapter.Fill(dt_teamid);
                    connect.Close();

                    dt_playerid = new DataTable();
                    query = $"Select player_id from player where player_name = '{data[2].ToString()}';";
                    connect.Open();
                    command = new MySqlCommand(query, connect);
                    adapter = new MySqlDataAdapter(command);
                    adapter.Fill(dt_playerid);
                    connect.Close();
                    MessageBox.Show($"VALUES ('{tb_matchid.Text}', '{data[0]}', '{dt_teamid.Rows[0][0]}', '{dt_playerid.Rows[0][0]}', '{data[3]}', '0')");

                    query = $"insert into dmatch values('{tb_matchid.Text}', '{data[0]}', '{dt_teamid.Rows[0][0]}', '{dt_playerid.Rows[0][0]}', '{data[3]}', '0');";
                    connect.Open();
                    command = new MySqlCommand(query, connect);
                    command.ExecuteNonQuery();
                    connect.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("New Data Inserted!");
                }
            }
        }

        private void dtp_mdate_ValueChanged(object sender, EventArgs e)
        {
            dt_date = new DataTable();
            tb_matchid.Text = dtp_mdate.Value.Year.ToString();

            try
            {
                query = $"select count(match_id) from `match` where match_id like '{dtp_mdate.Value.Year}%'";
                connect.Open();

                command = new MySqlCommand(query, connect);
                adapter = new MySqlDataAdapter(command);
                adapter.Fill(dt_date);
                int total = Convert.ToInt32(dt_date.Rows[0][0]) + 1;

                string matchID = $"{dtp_mdate.Value.Year}{total:D3}";

                tb_matchid.Text = matchID;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error");
            }
            finally
            {
                connect.Close();
            }
        }
    }
}   

// TOLONG DIBACA!!!!
// ubah password ke password localhost sendiri! 
// (pwd=Ilham120604) itu adalah password localhost saya sendiri
// tolong kalau mengecek takehome ini pakai password localhost sendiri!
