using Personal_Finance_Tracker.Models;
using Personal_Finance_Tracker.Services;

namespace Personal_Finance_Tracker.Forms
{
    public partial class ReportForm : Form
    {
        private User currentUser;

        public ReportForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            LoadReport();
        }

        private void LoadReport()
        {
            decimal totalIncome = TransactionService.GetTotalIncome(currentUser.UserId);
            decimal totalExpenses = TransactionService.GetTotalExpenses(currentUser.UserId);
            decimal savings = totalIncome - totalExpenses;

            lblReportIncome.Text = $"${totalIncome:N2}";
            lblReportExpenses.Text = $"${totalExpenses:N2}";
            lblReportSavings.Text = $"${savings:N2}";
            lblReportSavings.ForeColor = savings >= 0 ? Color.Green : Color.Red;

            var categoryExpenses = TransactionService.GetExpensesByCategory(currentUser.UserId);
            
            lstCategoryBreakdown.Items.Clear();
            foreach (var category in categoryExpenses.OrderByDescending(x => x.Value))
            {
                decimal percentage = totalExpenses > 0 ? (category.Value / totalExpenses) * 100 : 0;
                lstCategoryBreakdown.Items.Add($"{category.Key}: ${category.Value:N2} ({percentage:N1}%)");
            }

            var transactions = TransactionService.GetTransactions(currentUser.UserId);
            
            if (transactions.Count > 0)
            {
                var lastMonth = DateTime.Now.AddMonths(-1);
                var thisMonthTransactions = transactions.Where(t => t.Date >= lastMonth).ToList();
                
                decimal thisMonthIncome = thisMonthTransactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
                decimal thisMonthExpenses = thisMonthTransactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);
                
                lblMonthlyIncome.Text = $"${thisMonthIncome:N2}";
                lblMonthlyExpenses.Text = $"${thisMonthExpenses:N2}";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                    FileName = $"FinanceReport_{DateTime.Now:yyyyMMdd}.txt"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    var transactions = TransactionService.GetTransactions(currentUser.UserId);
                    using (var writer = new StreamWriter(saveDialog.FileName))
                    {
                        writer.WriteLine("=== FINANCE TRACKER REPORT ===");
                        writer.WriteLine($"Generated: {DateTime.Now}");
                        writer.WriteLine($"User: {currentUser.Username}");
                        writer.WriteLine();
                        writer.WriteLine($"Total Income: {lblReportIncome.Text}");
                        writer.WriteLine($"Total Expenses: {lblReportExpenses.Text}");
                        writer.WriteLine($"Net Savings: {lblReportSavings.Text}");
                        writer.WriteLine();
                        writer.WriteLine("=== EXPENSE BREAKDOWN BY CATEGORY ===");
                        foreach (var item in lstCategoryBreakdown.Items)
                        {
                            writer.WriteLine(item.ToString());
                        }
                        writer.WriteLine();
                        writer.WriteLine("=== TRANSACTION HISTORY ===");
                        foreach (var t in transactions)
                        {
                            writer.WriteLine($"{t.Date:yyyy-MM-dd} | {t.Type} | {t.Category} | ${t.Amount:N2} | {t.Description}");
                        }
                    }
                    
                    MessageBox.Show("Report exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
