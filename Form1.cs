using Personal_Finance_Tracker.Forms;
using Personal_Finance_Tracker.Models;
using Personal_Finance_Tracker.Services;

namespace Personal_Finance_Tracker
{
    public partial class Form1 : Form
    {
        private User currentUser;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(User user)
        {
            InitializeComponent();
            currentUser = user;
            lblWelcome.Text = $"Welcome, {user.Username}!";
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            decimal totalIncome = TransactionService.GetTotalIncome(currentUser.UserId);
            decimal totalExpenses = TransactionService.GetTotalExpenses(currentUser.UserId);
            decimal savings = totalIncome - totalExpenses;

            lblTotalIncome.Text = $"${totalIncome:N2}";
            lblTotalExpenses.Text = $"${totalExpenses:N2}";
            lblSavings.Text = $"${savings:N2}";
            lblSavings.ForeColor = savings >= 0 ? Color.Green : Color.Red;

            LoadTransactions();
        }

        private void LoadTransactions()
        {
            var transactions = TransactionService.GetTransactions(currentUser.UserId);
            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = transactions;

            if (dgvTransactions.Columns.Contains("TransactionId"))
                dgvTransactions.Columns["TransactionId"].Visible = false;
            if (dgvTransactions.Columns.Contains("UserId"))
                dgvTransactions.Columns["UserId"].Visible = false;
        }

        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            var addForm = new AddTransactionForm(currentUser);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadDashboard();
            }
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            var reportForm = new ReportForm(currentUser);
            reportForm.ShowDialog();
        }

        private void btnDeleteTransaction_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    int transactionId = Convert.ToInt32(dgvTransactions.SelectedRows[0].Cells["TransactionId"].Value);
                    TransactionService.DeleteTransaction(transactionId);
                    LoadDashboard();
                    MessageBox.Show("Transaction deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a transaction to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }
    }
}
