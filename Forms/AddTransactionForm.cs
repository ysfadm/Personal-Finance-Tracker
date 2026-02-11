using Personal_Finance_Tracker.Models;
using Personal_Finance_Tracker.Services;

namespace Personal_Finance_Tracker.Forms
{
    public partial class AddTransactionForm : Form
    {
        private User currentUser;

        public AddTransactionForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            LoadCategories();
        }

        private void LoadCategories()
        {
            // Income categories
            string[] incomeCategories = { "Salary", "Freelance", "Investment", "Gift", "Other Income" };
            // Expense categories
            string[] expenseCategories = { "Food", "Transportation", "Housing", "Utilities", "Entertainment", "Healthcare", "Shopping", "Education", "Other Expense" };

            cmbCategory.Items.Clear();
            if (rbIncome.Checked)
            {
                cmbCategory.Items.AddRange(incomeCategories);
            }
            else
            {
                cmbCategory.Items.AddRange(expenseCategories);
            }
            
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private void rbIncome_CheckedChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void rbExpense_CheckedChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbCategory.Text))
            {
                MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var transaction = new Transaction
                {
                    UserId = currentUser.UserId,
                    Type = rbIncome.Checked ? "Income" : "Expense",
                    Category = cmbCategory.Text,
                    Amount = amount,
                    Date = dtpDate.Value,
                    Description = txtDescription.Text
                };

                TransactionService.AddTransaction(transaction);
                MessageBox.Show("Transaction added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
