namespace Personal_Finance_Tracker
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWelcome;
        private Panel pnlSummary;
        private Label lblIncomeLabel;
        private Label lblTotalIncome;
        private Label lblExpensesLabel;
        private Label lblTotalExpenses;
        private Label lblSavingsLabel;
        private Label lblSavings;
        private DataGridView dgvTransactions;
        private Button btnAddTransaction;
        private Button btnDeleteTransaction;
        private Button btnViewReports;
        private Button btnRefresh;
        private Label lblTransactionsTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new Label();
            this.pnlSummary = new Panel();
            this.lblIncomeLabel = new Label();
            this.lblTotalIncome = new Label();
            this.lblExpensesLabel = new Label();
            this.lblTotalExpenses = new Label();
            this.lblSavingsLabel = new Label();
            this.lblSavings = new Label();
            this.dgvTransactions = new DataGridView();
            this.btnAddTransaction = new Button();
            this.btnDeleteTransaction = new Button();
            this.btnViewReports = new Button();
            this.btnRefresh = new Button();
            this.lblTransactionsTitle = new Label();
            this.pnlSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.SuspendLayout();
            
            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblWelcome.Location = new Point(20, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(250, 37);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, User!";
            
            // pnlSummary
            this.pnlSummary.BackColor = Color.FromArgb(240, 240, 240);
            this.pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSummary.Controls.Add(this.lblSavings);
            this.pnlSummary.Controls.Add(this.lblSavingsLabel);
            this.pnlSummary.Controls.Add(this.lblTotalExpenses);
            this.pnlSummary.Controls.Add(this.lblExpensesLabel);
            this.pnlSummary.Controls.Add(this.lblTotalIncome);
            this.pnlSummary.Controls.Add(this.lblIncomeLabel);
            this.pnlSummary.Location = new Point(20, 70);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new Size(950, 100);
            this.pnlSummary.TabIndex = 1;
            
            // lblIncomeLabel
            this.lblIncomeLabel.AutoSize = true;
            this.lblIncomeLabel.Font = new Font("Segoe UI", 10F);
            this.lblIncomeLabel.Location = new Point(30, 20);
            this.lblIncomeLabel.Name = "lblIncomeLabel";
            this.lblIncomeLabel.Size = new Size(105, 23);
            this.lblIncomeLabel.TabIndex = 0;
            this.lblIncomeLabel.Text = "Total Income:";
            
            // lblTotalIncome
            this.lblTotalIncome.AutoSize = true;
            this.lblTotalIncome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTotalIncome.ForeColor = Color.Green;
            this.lblTotalIncome.Location = new Point(30, 50);
            this.lblTotalIncome.Name = "lblTotalIncome";
            this.lblTotalIncome.Size = new Size(80, 32);
            this.lblTotalIncome.TabIndex = 1;
            this.lblTotalIncome.Text = "$0.00";
            
            // lblExpensesLabel
            this.lblExpensesLabel.AutoSize = true;
            this.lblExpensesLabel.Font = new Font("Segoe UI", 10F);
            this.lblExpensesLabel.Location = new Point(330, 20);
            this.lblExpensesLabel.Name = "lblExpensesLabel";
            this.lblExpensesLabel.Size = new Size(124, 23);
            this.lblExpensesLabel.TabIndex = 2;
            this.lblExpensesLabel.Text = "Total Expenses:";
            
            // lblTotalExpenses
            this.lblTotalExpenses.AutoSize = true;
            this.lblTotalExpenses.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTotalExpenses.ForeColor = Color.Red;
            this.lblTotalExpenses.Location = new Point(330, 50);
            this.lblTotalExpenses.Name = "lblTotalExpenses";
            this.lblTotalExpenses.Size = new Size(80, 32);
            this.lblTotalExpenses.TabIndex = 3;
            this.lblTotalExpenses.Text = "$0.00";
            
            // lblSavingsLabel
            this.lblSavingsLabel.AutoSize = true;
            this.lblSavingsLabel.Font = new Font("Segoe UI", 10F);
            this.lblSavingsLabel.Location = new Point(650, 20);
            this.lblSavingsLabel.Name = "lblSavingsLabel";
            this.lblSavingsLabel.Size = new Size(110, 23);
            this.lblSavingsLabel.TabIndex = 4;
            this.lblSavingsLabel.Text = "Total Savings:";
            
            // lblSavings
            this.lblSavings.AutoSize = true;
            this.lblSavings.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblSavings.ForeColor = Color.Green;
            this.lblSavings.Location = new Point(650, 50);
            this.lblSavings.Name = "lblSavings";
            this.lblSavings.Size = new Size(80, 32);
            this.lblSavings.TabIndex = 5;
            this.lblSavings.Text = "$0.00";
            
            // lblTransactionsTitle
            this.lblTransactionsTitle.AutoSize = true;
            this.lblTransactionsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTransactionsTitle.Location = new Point(20, 190);
            this.lblTransactionsTitle.Name = "lblTransactionsTitle";
            this.lblTransactionsTitle.Size = new Size(180, 28);
            this.lblTransactionsTitle.TabIndex = 2;
            this.lblTransactionsTitle.Text = "Recent Transactions";
            
            // dgvTransactions
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            this.dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.Location = new Point(20, 230);
            this.dgvTransactions.MultiSelect = false;
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.RowHeadersWidth = 51;
            this.dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.Size = new Size(950, 300);
            this.dgvTransactions.TabIndex = 3;
            
            // btnAddTransaction
            this.btnAddTransaction.BackColor = Color.FromArgb(40, 167, 69);
            this.btnAddTransaction.FlatStyle = FlatStyle.Flat;
            this.btnAddTransaction.ForeColor = Color.White;
            this.btnAddTransaction.Location = new Point(20, 550);
            this.btnAddTransaction.Name = "btnAddTransaction";
            this.btnAddTransaction.Size = new Size(180, 45);
            this.btnAddTransaction.TabIndex = 4;
            this.btnAddTransaction.Text = "➕ Add Transaction";
            this.btnAddTransaction.UseVisualStyleBackColor = false;
            this.btnAddTransaction.Click += new EventHandler(this.btnAddTransaction_Click);
            
            // btnDeleteTransaction
            this.btnDeleteTransaction.BackColor = Color.FromArgb(220, 53, 69);
            this.btnDeleteTransaction.FlatStyle = FlatStyle.Flat;
            this.btnDeleteTransaction.ForeColor = Color.White;
            this.btnDeleteTransaction.Location = new Point(220, 550);
            this.btnDeleteTransaction.Name = "btnDeleteTransaction";
            this.btnDeleteTransaction.Size = new Size(180, 45);
            this.btnDeleteTransaction.TabIndex = 5;
            this.btnDeleteTransaction.Text = "🗑️ Delete";
            this.btnDeleteTransaction.UseVisualStyleBackColor = false;
            this.btnDeleteTransaction.Click += new EventHandler(this.btnDeleteTransaction_Click);
            
            // btnViewReports
            this.btnViewReports.BackColor = Color.FromArgb(0, 123, 255);
            this.btnViewReports.FlatStyle = FlatStyle.Flat;
            this.btnViewReports.ForeColor = Color.White;
            this.btnViewReports.Location = new Point(420, 550);
            this.btnViewReports.Name = "btnViewReports";
            this.btnViewReports.Size = new Size(180, 45);
            this.btnViewReports.TabIndex = 6;
            this.btnViewReports.Text = "📊 View Reports";
            this.btnViewReports.UseVisualStyleBackColor = false;
            this.btnViewReports.Click += new EventHandler(this.btnViewReports_Click);
            
            // btnRefresh
            this.btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(620, 550);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(180, 45);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "🔄 Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
            
            // Form1
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(990, 620);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.btnDeleteTransaction);
            this.Controls.Add(this.btnAddTransaction);
            this.Controls.Add(this.dgvTransactions);
            this.Controls.Add(this.lblTransactionsTitle);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Finance Tracker - Dashboard";
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
