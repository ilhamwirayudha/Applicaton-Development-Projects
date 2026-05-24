namespace BankingApplication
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
            RegisterButton = new Button();
            RegisterUsernameTextBox = new TextBox();
            RegisterPasswordTextBox = new TextBox();
            LogoutButton = new Button();
            ShowWithdrawButton = new Button();
            BalanceLabel = new Label();
            ShowDepositButton = new Button();
            DepositButton = new Button();
            DepositAmountTextBox = new TextBox();
            WithdrawButton = new Button();
            WithdrawAmountTextBox = new TextBox();
            WithdrawAmoutLabel = new Label();
            RegisterShowButton = new Button();
            LoginButton = new Button();
            LoginUsernameTextBox = new TextBox();
            LoginPasswordTextBox = new TextBox();
            LoginPanel = new Panel();
            TandaPassLoginLabel = new Label();
            TandaUsrnmLoginLabel = new Label();
            RegisterPanel = new Panel();
            TandaPassRegLabel = new Label();
            TandaUsrnmRegLabel = new Label();
            BalancePanel = new Panel();
            BalanceTotalLabel = new Label();
            DepositPanel = new Panel();
            DepositAmountLabel = new Label();
            WithdrawPanel = new Panel();
            UcBankLabel = new Label();
            LoginPanel.SuspendLayout();
            RegisterPanel.SuspendLayout();
            BalancePanel.SuspendLayout();
            DepositPanel.SuspendLayout();
            WithdrawPanel.SuspendLayout();
            SuspendLayout();
            // 
            // RegisterButton
            // 
            RegisterButton.Location = new Point(89, 71);
            RegisterButton.Name = "RegisterButton";
            RegisterButton.Size = new Size(75, 23);
            RegisterButton.TabIndex = 4;
            RegisterButton.Text = "Register";
            RegisterButton.UseVisualStyleBackColor = true;
            RegisterButton.Click += RegisterButton_Click;
            // 
            // RegisterUsernameTextBox
            // 
            RegisterUsernameTextBox.Location = new Point(75, 13);
            RegisterUsernameTextBox.Name = "RegisterUsernameTextBox";
            RegisterUsernameTextBox.Size = new Size(100, 23);
            RegisterUsernameTextBox.TabIndex = 5;
            // 
            // RegisterPasswordTextBox
            // 
            RegisterPasswordTextBox.Location = new Point(75, 42);
            RegisterPasswordTextBox.Name = "RegisterPasswordTextBox";
            RegisterPasswordTextBox.Size = new Size(100, 23);
            RegisterPasswordTextBox.TabIndex = 4;
            // 
            // LogoutButton
            // 
            LogoutButton.Location = new Point(100, 96);
            LogoutButton.Name = "LogoutButton";
            LogoutButton.Size = new Size(75, 23);
            LogoutButton.TabIndex = 6;
            LogoutButton.Text = "Log Out";
            LogoutButton.UseVisualStyleBackColor = true;
            LogoutButton.Click += LogoutButton_Click;
            // 
            // ShowWithdrawButton
            // 
            ShowWithdrawButton.Location = new Point(100, 67);
            ShowWithdrawButton.Name = "ShowWithdrawButton";
            ShowWithdrawButton.Size = new Size(75, 23);
            ShowWithdrawButton.TabIndex = 5;
            ShowWithdrawButton.Text = "Withdraw";
            ShowWithdrawButton.UseVisualStyleBackColor = true;
            ShowWithdrawButton.Click += ShowWithdrawButton_Click;
            // 
            // BalanceLabel
            // 
            BalanceLabel.AutoSize = true;
            BalanceLabel.Location = new Point(12, 32);
            BalanceLabel.Name = "BalanceLabel";
            BalanceLabel.Size = new Size(54, 15);
            BalanceLabel.TabIndex = 0;
            BalanceLabel.Text = "Balance :";
            // 
            // ShowDepositButton
            // 
            ShowDepositButton.Location = new Point(100, 38);
            ShowDepositButton.Name = "ShowDepositButton";
            ShowDepositButton.Size = new Size(75, 23);
            ShowDepositButton.TabIndex = 4;
            ShowDepositButton.Text = "Deposit";
            ShowDepositButton.UseVisualStyleBackColor = true;
            ShowDepositButton.Click += ShowDepositButton_Click;
            // 
            // DepositButton
            // 
            DepositButton.Location = new Point(59, 100);
            DepositButton.Name = "DepositButton";
            DepositButton.Size = new Size(75, 23);
            DepositButton.TabIndex = 7;
            DepositButton.Text = "Deposit";
            DepositButton.UseVisualStyleBackColor = true;
            DepositButton.Click += DepositButton_Click;
            // 
            // DepositAmountTextBox
            // 
            DepositAmountTextBox.Location = new Point(47, 55);
            DepositAmountTextBox.Name = "DepositAmountTextBox";
            DepositAmountTextBox.Size = new Size(100, 23);
            DepositAmountTextBox.TabIndex = 6;
            // 
            // WithdrawButton
            // 
            WithdrawButton.Location = new Point(58, 100);
            WithdrawButton.Name = "WithdrawButton";
            WithdrawButton.Size = new Size(85, 23);
            WithdrawButton.TabIndex = 8;
            WithdrawButton.Text = "Withdraw";
            WithdrawButton.UseVisualStyleBackColor = true;
            WithdrawButton.Click += WithdrawButton_Click;
            // 
            // WithdrawAmountTextBox
            // 
            WithdrawAmountTextBox.Location = new Point(49, 55);
            WithdrawAmountTextBox.Name = "WithdrawAmountTextBox";
            WithdrawAmountTextBox.Size = new Size(100, 23);
            WithdrawAmountTextBox.TabIndex = 8;
            // 
            // WithdrawAmoutLabel
            // 
            WithdrawAmoutLabel.AutoSize = true;
            WithdrawAmoutLabel.Location = new Point(44, 16);
            WithdrawAmoutLabel.Name = "WithdrawAmoutLabel";
            WithdrawAmoutLabel.Size = new Size(111, 15);
            WithdrawAmoutLabel.TabIndex = 7;
            WithdrawAmoutLabel.Text = "Withdraw Amount :";
            // 
            // RegisterShowButton
            // 
            RegisterShowButton.Location = new Point(90, 100);
            RegisterShowButton.Name = "RegisterShowButton";
            RegisterShowButton.Size = new Size(75, 23);
            RegisterShowButton.TabIndex = 3;
            RegisterShowButton.Text = "Register";
            RegisterShowButton.UseVisualStyleBackColor = true;
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(90, 71);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(75, 23);
            LoginButton.TabIndex = 2;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // LoginUsernameTextBox
            // 
            LoginUsernameTextBox.Location = new Point(76, 13);
            LoginUsernameTextBox.Name = "LoginUsernameTextBox";
            LoginUsernameTextBox.Size = new Size(100, 23);
            LoginUsernameTextBox.TabIndex = 1;
            // 
            // LoginPasswordTextBox
            // 
            LoginPasswordTextBox.Location = new Point(76, 42);
            LoginPasswordTextBox.Name = "LoginPasswordTextBox";
            LoginPasswordTextBox.Size = new Size(100, 23);
            LoginPasswordTextBox.TabIndex = 0;
            // 
            // LoginPanel
            // 
            LoginPanel.BorderStyle = BorderStyle.FixedSingle;
            LoginPanel.Controls.Add(TandaPassLoginLabel);
            LoginPanel.Controls.Add(TandaUsrnmLoginLabel);
            LoginPanel.Controls.Add(LoginUsernameTextBox);
            LoginPanel.Controls.Add(LoginPasswordTextBox);
            LoginPanel.Controls.Add(LoginButton);
            LoginPanel.Controls.Add(RegisterShowButton);
            LoginPanel.Location = new Point(12, 80);
            LoginPanel.Name = "LoginPanel";
            LoginPanel.Size = new Size(190, 151);
            LoginPanel.TabIndex = 9;
            // 
            // TandaPassLoginLabel
            // 
            TandaPassLoginLabel.AutoSize = true;
            TandaPassLoginLabel.Location = new Point(3, 45);
            TandaPassLoginLabel.Name = "TandaPassLoginLabel";
            TandaPassLoginLabel.Size = new Size(63, 15);
            TandaPassLoginLabel.TabIndex = 16;
            TandaPassLoginLabel.Text = "Password :";
            // 
            // TandaUsrnmLoginLabel
            // 
            TandaUsrnmLoginLabel.AutoSize = true;
            TandaUsrnmLoginLabel.Location = new Point(3, 16);
            TandaUsrnmLoginLabel.Name = "TandaUsrnmLoginLabel";
            TandaUsrnmLoginLabel.Size = new Size(66, 15);
            TandaUsrnmLoginLabel.TabIndex = 15;
            TandaUsrnmLoginLabel.Text = "Username :";
            // 
            // RegisterPanel
            // 
            RegisterPanel.BorderStyle = BorderStyle.FixedSingle;
            RegisterPanel.Controls.Add(TandaPassRegLabel);
            RegisterPanel.Controls.Add(TandaUsrnmRegLabel);
            RegisterPanel.Controls.Add(RegisterUsernameTextBox);
            RegisterPanel.Controls.Add(RegisterPasswordTextBox);
            RegisterPanel.Controls.Add(RegisterButton);
            RegisterPanel.Location = new Point(404, 80);
            RegisterPanel.Name = "RegisterPanel";
            RegisterPanel.Size = new Size(190, 151);
            RegisterPanel.TabIndex = 10;
            // 
            // TandaPassRegLabel
            // 
            TandaPassRegLabel.AutoSize = true;
            TandaPassRegLabel.Location = new Point(3, 45);
            TandaPassRegLabel.Name = "TandaPassRegLabel";
            TandaPassRegLabel.Size = new Size(63, 15);
            TandaPassRegLabel.TabIndex = 18;
            TandaPassRegLabel.Text = "Password :";
            // 
            // TandaUsrnmRegLabel
            // 
            TandaUsrnmRegLabel.AutoSize = true;
            TandaUsrnmRegLabel.Location = new Point(3, 16);
            TandaUsrnmRegLabel.Name = "TandaUsrnmRegLabel";
            TandaUsrnmRegLabel.Size = new Size(66, 15);
            TandaUsrnmRegLabel.TabIndex = 17;
            TandaUsrnmRegLabel.Text = "Username :";
            // 
            // BalancePanel
            // 
            BalancePanel.BorderStyle = BorderStyle.FixedSingle;
            BalancePanel.Controls.Add(BalanceTotalLabel);
            BalancePanel.Controls.Add(BalanceLabel);
            BalancePanel.Controls.Add(ShowDepositButton);
            BalancePanel.Controls.Add(ShowWithdrawButton);
            BalancePanel.Controls.Add(LogoutButton);
            BalancePanel.Location = new Point(208, 80);
            BalancePanel.Name = "BalancePanel";
            BalancePanel.Size = new Size(190, 151);
            BalancePanel.TabIndex = 12;
            // 
            // BalanceTotalLabel
            // 
            BalanceTotalLabel.AutoSize = true;
            BalanceTotalLabel.Location = new Point(14, 71);
            BalanceTotalLabel.Name = "BalanceTotalLabel";
            BalanceTotalLabel.Size = new Size(16, 15);
            BalanceTotalLabel.TabIndex = 7;
            BalanceTotalLabel.Text = "...";
            // 
            // DepositPanel
            // 
            DepositPanel.BorderStyle = BorderStyle.FixedSingle;
            DepositPanel.Controls.Add(DepositAmountLabel);
            DepositPanel.Controls.Add(DepositAmountTextBox);
            DepositPanel.Controls.Add(DepositButton);
            DepositPanel.Location = new Point(12, 246);
            DepositPanel.Name = "DepositPanel";
            DepositPanel.Size = new Size(190, 151);
            DepositPanel.TabIndex = 13;
            // 
            // DepositAmountLabel
            // 
            DepositAmountLabel.AutoSize = true;
            DepositAmountLabel.Location = new Point(47, 16);
            DepositAmountLabel.Name = "DepositAmountLabel";
            DepositAmountLabel.Size = new Size(100, 15);
            DepositAmountLabel.TabIndex = 9;
            DepositAmountLabel.Text = "Deposit Amount :";
            // 
            // WithdrawPanel
            // 
            WithdrawPanel.BorderStyle = BorderStyle.FixedSingle;
            WithdrawPanel.Controls.Add(WithdrawAmoutLabel);
            WithdrawPanel.Controls.Add(WithdrawAmountTextBox);
            WithdrawPanel.Controls.Add(WithdrawButton);
            WithdrawPanel.Location = new Point(208, 246);
            WithdrawPanel.Name = "WithdrawPanel";
            WithdrawPanel.Size = new Size(193, 151);
            WithdrawPanel.TabIndex = 14;
            // 
            // UcBankLabel
            // 
            UcBankLabel.AutoSize = true;
            UcBankLabel.Font = new Font("Segoe UI Black", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            UcBankLabel.Location = new Point(208, 9);
            UcBankLabel.Name = "UcBankLabel";
            UcBankLabel.Size = new Size(192, 50);
            UcBankLabel.TabIndex = 15;
            UcBankLabel.Text = "UC BANK";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(604, 407);
            Controls.Add(UcBankLabel);
            Controls.Add(WithdrawPanel);
            Controls.Add(DepositPanel);
            Controls.Add(RegisterPanel);
            Controls.Add(LoginPanel);
            Controls.Add(BalancePanel);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            LoginPanel.ResumeLayout(false);
            LoginPanel.PerformLayout();
            RegisterPanel.ResumeLayout(false);
            RegisterPanel.PerformLayout();
            BalancePanel.ResumeLayout(false);
            BalancePanel.PerformLayout();
            DepositPanel.ResumeLayout(false);
            DepositPanel.PerformLayout();
            WithdrawPanel.ResumeLayout(false);
            WithdrawPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button RegisterButton;
        private TextBox RegisterUsernameTextBox;
        private TextBox RegisterPasswordTextBox;
        private Button LogoutButton;
        private Button ShowWithdrawButton;
        private Label BalanceLabel;
        private Button ShowDepositButton;
        private Button DepositButton;
        private TextBox DepositAmountTextBox;
        private Button WithdrawButton;
        private TextBox WithdrawAmountTextBox;
        private Label WithdrawAmoutLabel;
        private TextBox LoginPasswordTextBox;
        private TextBox LoginUsernameTextBox;
        private Button LoginButton;
        private Button RegisterShowButton;
        private Panel LoginPanel;
        private Panel RegisterPanel;
        private Panel BalancePanel;
        private Panel DepositPanel;
        private Panel WithdrawPanel;
        private Label BalanceTotalLabel;
        private Label TandaPassLoginLabel;
        private Label TandaUsrnmLoginLabel;
        private Label TandaPassRegLabel;
        private Label TandaUsrnmRegLabel;
        private Label DepositAmountLabel;
        private Label UcBankLabel;
    }
}