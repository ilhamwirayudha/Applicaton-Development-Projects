using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace BankingApplication
{
    public partial class Form1 : Form
    {
        public Dictionary<string, string> credentials = new Dictionary<string, string>();

        public Dictionary<string, string> balance = new Dictionary<string, string>();

        public string screenbalance;

        public string usrnm;

        public string pass;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            usrnm = RegisterUsernameTextBox.Text;

            pass = RegisterPasswordTextBox.Text;

            if (string.IsNullOrEmpty(usrnm) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Tolong Isi Username & Password!");
                return;
            }
            if (credentials.ContainsKey(usrnm))
            {
                MessageBox.Show("Username telah terpakai, buatlah yang baru!");
                return;
            }
            else
            {
                credentials.Add(usrnm, pass);

                balance.Add(usrnm, "0");

                MessageBox.Show("Berhasil membuat akun!");

                RegisterUsernameTextBox.Clear();

                RegisterPasswordTextBox.Clear();

                RegisterPanel.Visible = false;

                LoginPanel.Visible = true;
            }

        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            usrnm = LoginUsernameTextBox.Text;
            pass = LoginPasswordTextBox.Text;

            if (string.IsNullOrEmpty(usrnm) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Tolong Isi Username & Password!");
                return;
            }
            if (credentials.ContainsKey(usrnm))
            {
                if (credentials[usrnm] == pass)
                {
                    MessageBox.Show("Selamat Datang");
                    screenbalance = string.Format("{0:#,0}", balance[usrnm]).Replace(",", ".");
                    BalanceLabel.Text = "Rp. " + screenbalance + ",00";
                    LoginUsernameTextBox.Clear();
                    LoginPasswordTextBox.Clear();
                    LoginPanel.Visible = false;
                    LoginPanel.Visible = true;
                }
                else
                {
                    MessageBox.Show("Password salah!");
                }
            }
            else
            {
                MessageBox.Show("Akun tidak ditemukan!");
            }
        }

        private void ShowDepositButton_Click(object sender, EventArgs e)
        {
            DepositPanel.Visible = true;
            BalancePanel.Visible = false;
        }

        private void ShowWithdrawButton_Click(object sender, EventArgs e)
        {
            WithdrawPanel.Visible = true;
            BalancePanel.Visible = false;
        }

        private void DepositButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(DepositAmountTextBox.Text))
            {
                MessageBox.Show("Isi Jumlah Deposit!");
                return;
            }
            else
            {
                int depinptamount = int.Parse(DepositAmountTextBox.Text);
                int balancenow = int.Parse(balance[usrnm]);
                if (depinptamount > 0)
                {
                    balancenow += depinptamount;
                    balance[usrnm] = balancenow.ToString();
                    screenbalance = string.Format("{0:#,0}", balance[usrnm]).Replace(",", ".");
                    BalanceTotalLabel.Text = "Rp. " + screenbalance + ",00";
                    MessageBox.Show("Berhasil Deposit!");
                    DepositAmountTextBox.Clear();
                    BalancePanel.Visible = true;
                    DepositPanel.Visible = false;
                }
                else if (depinptamount < 1)
                {
                    MessageBox.Show("Jumlah Deposit Harus Lebih Dari 1!");
                }
            }
        }

        private void WithdrawButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(WithdrawAmountTextBox.Text))
            {
                MessageBox.Show("Isi Jumlah Withdraw!");
                return;
            }
            else
            {
                int wthdrwamount = int.Parse(WithdrawAmountTextBox.Text);
                int balancenow = int.Parse(balance[usrnm]);

                if (wthdrwamount > 0)
                {
                    balancenow -= wthdrwamount;
                    balance[usrnm] = balancenow.ToString();
                    screenbalance = string.Format("{0:#,0}", balance[usrnm]).Replace(",", ".");
                    BalanceTotalLabel.Text = "Rp" + screenbalance + ",00";
                    MessageBox.Show("Berhasil Withdraw");
                    WithdrawAmountTextBox.Clear();
                    WithdrawPanel.Visible = true;
                    DepositPanel.Visible = false;
                }
                else if (wthdrwamount < 1)
                {
                    MessageBox.Show("Jumlah Withdraw Harus Lebih Dari 1!");
                }
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            BalancePanel.Visible = false;

            DepositPanel.Visible = false;

            WithdrawPanel.Visible = false;

            RegisterPanel.Visible = false;

            LoginPanel.Visible = false;
        }
    }

}