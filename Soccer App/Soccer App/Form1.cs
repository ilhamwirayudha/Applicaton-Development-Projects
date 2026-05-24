using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Soccer_App
{
    public partial class Form1 : Form
    {
        private List<Team> teams;
        public Form1()
        {
            InitializeComponent();
            teams = new List<Team>();
            InitializeTeams();
            UpdateTeamComboBox();
        }

        private void InitializeTeams()
        {
            Team PSG = new Team("Paris Saint-Germain", "France", "Paris City");
            PSG.Players.Add(new Player("Keylor Navas", "1", "Goalkeeper"));
            PSG.Players.Add(new Player("Achraf Hakimi", "2", "Defender"));
            PSG.Players.Add(new Player("Presnel Kimpembe", "3", "Defender"));
            PSG.Players.Add(new Player("Manuel Ugarte", "4", "Midfielder"));
            PSG.Players.Add(new Player("Kylian Mbappé", "7", "Forward"));
            PSG.Players.Add(new Player("Fabián Ruiz", "8", "Midfielder"));
            PSG.Players.Add(new Player("Gonçalo Ramos", "9", "Forward"));
            PSG.Players.Add(new Player("Ousmane Dembélé", "10", "Midfielder"));
            PSG.Players.Add(new Player("Marco Asensio", "11", "Forward"));
            PSG.Players.Add(new Player("Danilo Pereira", "15", "Defender"));
            PSG.Players.Add(new Player("Marquinhos", "5", "Defender"));
            teams.Add(PSG);

            Team bayern = new Team("Bayern Munich", "German", "Munich");
            bayern.Players.Add(new Player("Manuel Neuer", "1", "Goalkeeper"));
            bayern.Players.Add(new Player("Dayot Upamecano", "2", "Defender"));
            bayern.Players.Add(new Player("Kim Min-jae", "3", "Defender"));
            bayern.Players.Add(new Player("Matthijs de Ligt", "4", "Defender"));
            bayern.Players.Add(new Player("Joshua Kimmich", "5", "Midfielder"));
            bayern.Players.Add(new Player("Serge Gnabry", "6", "Forward"));
            bayern.Players.Add(new Player("Leon Goretzka", "8", "Midfielder"));
            bayern.Players.Add(new Player("Harry Kane", "9", "Forward"));
            bayern.Players.Add(new Player("Leroy Sané", "10", "Forward"));
            bayern.Players.Add(new Player("Kingsley Coman", "11", "Forward"));
            bayern.Players.Add(new Player("Eric Maxim Choupo-Moting", "13", "Forward"));
            teams.Add(bayern);

            Team dortmund = new Team("Borussia Dortmund", "German", "Dortmund City");
            dortmund.Players.Add(new Player("Gregor Kobel", "1", "Goalkeeper"));
            dortmund.Players.Add(new Player("Mateu Morey", "2", "Defender"));
            dortmund.Players.Add(new Player("Nico Schlotterbeck", "4", "Defender"));
            dortmund.Players.Add(new Player("Ramy Bensebaini", "5", "Defender"));
            dortmund.Players.Add(new Player("Salih Özcan", "6", "Midfielder"));
            dortmund.Players.Add(new Player("Felix Nmecha", "8", "Midfielder"));
            dortmund.Players.Add(new Player("Sébastien Haller", "9", "Forward"));
            dortmund.Players.Add(new Player("Jadon Sancho", "10", "Forward"));
            dortmund.Players.Add(new Player("Marco Reus", "11", "Forward"));
            dortmund.Players.Add(new Player("Niclas Füllkrug", "14", "Forward"));
            dortmund.Players.Add(new Player("Mats Hummels", "15", "Defender"));
            teams.Add(dortmund);
        }

        private void UpdateTeamComboBox()
        {
            cb_team.Items.Clear();
            foreach (Team team in teams)
            {
                cb_team.Items.Add(team.TeamName);
            }
        }

        private void UpdatePlayerListBox()
        {
            lb_player.Items.Clear();
            if (cb_team.SelectedIndex >= 0)
            {
                Team selectedTeam = teams[cb_team.SelectedIndex];
                foreach (Player player in selectedTeam.Players)
                {
                    lb_player.Items.Add(player.ToString());
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_addplayer_Click(object sender, EventArgs e)
        {
            if (cb_team.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a team first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string playerName = tb_playername.Text;
            string playerNumber = tb_playernumber.Text;
            string playerPosition = tb_playerposition.Text;

            if (string.IsNullOrEmpty(playerName) || string.IsNullOrEmpty(playerNumber) || string.IsNullOrEmpty(playerPosition))
            {
                MessageBox.Show("Please fill in all fields to add a new player.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Team selectedTeam = teams[cb_team.SelectedIndex];
            if (selectedTeam.Players.Any(player => player.PlayerName.Equals(playerName)))
            {
                MessageBox.Show("Player with the same name already exists in the team.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Player newPlayer = new Player(playerName, playerNumber, playerPosition);
            selectedTeam.Players.Add(newPlayer);
            UpdatePlayerListBox();
            tb_playername.Clear();
            tb_playernumber.Clear();
            tb_playerposition.Clear();
        }

        private void btn_removeplayer_Click(object sender, EventArgs e)
        {
            if (cb_team.SelectedIndex < 0 || lb_player.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a team and a player to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Team selectedTeam = teams[cb_team.SelectedIndex];
            if (selectedTeam.Players.Count <= 11)
            {
                MessageBox.Show("Cannot remove player. Team must have at least 11 players.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedTeam.Players.RemoveAt(lb_player.SelectedIndex);
            UpdatePlayerListBox();
        }

        private void cb_team_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePlayerListBox();
        }

        public class Team
        {
            public string TeamName { get; set; }
            public string TeamCountry { get; set; }
            public string TeamCity { get; set; }
            public List<Player> Players { get; set; }

            public Team(string name, string country, string city)
            {
                TeamName = name;
                TeamCountry = country;
                TeamCity = city;
                Players = new List<Player>();
            }
        }

        public class Player
        {
            public string PlayerName { get; set; }
            public string PlayerNum { get; set; }
            public string PlayerPos { get; set; }

            public Player(string name, string num, string pos)
            {
                PlayerName = name;
                PlayerNum = num;
                PlayerPos = pos;
            }

            public override string ToString()
            {
                return $"{PlayerName} - #{PlayerNum} - {PlayerPos}";
            }
        }
    }
}