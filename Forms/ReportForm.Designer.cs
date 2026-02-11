namespace Personal_Finance_Tracker.Forms
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblIncomeTitle;
        private Label lblReportIncome;
        private Label lblExpensesTitle;
        private Label lblReportExpenses;
        private Label lblSavingsTitle;
        private Label lblReportSavings;
        private Label lblCategoryTitle;
        private ListBox lstCategoryBreakdown;
        private Label lblMonthlyTitle;
        private Label lblMonthlyIncomeLabel;
        private Label lblMonthlyIncome;
        private Label lblMonthlyExpensesLabel;
        private Label lblMonthlyExpenses;
        private Button btnExport;
        private Button btnClose;
        private Panel pnlSummary;
        private Panel pnlMonthly;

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
            this.lblTitle = new Label();
            this.pnlSummary = new Panel();
            this.lblIncomeTitle = new Label();
            this.lblReportIncome = new Label();
            this.lblExpensesTitle = new Label();
            this.lblReportExpenses = new Label();
            this.lblSavingsTitle = new Label();
            this.lblReportSavings = new Label();
            this.lblCategoryTitle = new Label();
            this.lstCategoryBreakdown = new ListBox();
            this.pnlMonthly = new Panel();
            this.lblMonthlyTitle = new Label();
            this.lblMonthlyIncomeLabel = new Label();
            this.lblMonthlyIncome = new Label();
            this.lblMonthlyExpensesLabel = new Label();
            this.lblMonthlyExpenses = new Label();
            this.btnExport = new Button();
            this.btnClose = new Button();
            this.pnlSummary.SuspendLayout();
            this.pnlMonthly.SuspendLayout();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(200, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Financial Report";
            
            // pnlSummary
            this.pnlSummary.BackColor = Color.FromArgb(240, 240, 240);
            this.pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSummary.Controls.Add(this.lblSavingsTitle);
            this.pnlSummary.Controls.Add(this.lblReportSavings);
            this.pnlSummary.Controls.Add(this.lblExpensesTitle);
            this.pnlSummary.Controls.Add(this.lblReportExpenses);
            this.pnlSummary.Controls.Add(this.lblIncomeTitle);
            this.pnlSummary.Controls.Add(this.lblReportIncome);
            this.pnlSummary.Location = new Point(20, 70);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new Size(660, 100);
            this.pnlSummary.TabIndex = 1;
            
            // lblIncomeTitle
            this.lblIncomeTitle.AutoSize = true;
            this.lblIncomeTitle.Font = new Font("Segoe UI", 9F);
            this.lblIncomeTitle.Location = new Point(20, 15);
            this.lblIncomeTitle.Name = "lblIncomeTitle";
            this.lblIncomeTitle.Size = new Size(85, 20);
            this.lblIncomeTitle.TabIndex = 0;
            this.lblIncomeTitle.Text = "Total Income";
            
            // lblReportIncome
            this.lblReportIncome.AutoSize = true;
            this.lblReportIncome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblReportIncome.ForeColor = Color.Green;
            this.lblReportIncome.Location = new Point(20, 45);
            this.lblReportIncome.Name = "lblReportIncome";
            this.lblReportIncome.Size = new Size(80, 32);
            this.lblReportIncome.TabIndex = 1;
            this.lblReportIncome.Text = "$0.00";
            
            // lblExpensesTitle
            this.lblExpensesTitle.AutoSize = true;
            this.lblExpensesTitle.Font = new Font("Segoe UI", 9F);
            this.lblExpensesTitle.Location = new Point(240, 15);
            this.lblExpensesTitle.Name = "lblExpensesTitle";
            this.lblExpensesTitle.Size = new Size(101, 20);
            this.lblExpensesTitle.TabIndex = 2;
            this.lblExpensesTitle.Text = "Total Expenses";
            
            // lblReportExpenses
            this.lblReportExpenses.AutoSize = true;
            this.lblReportExpenses.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblReportExpenses.ForeColor = Color.Red;
            this.lblReportExpenses.Location = new Point(240, 45);
            this.lblReportExpenses.Name = "lblReportExpenses";
            this.lblReportExpenses.Size = new Size(80, 32);
            this.lblReportExpenses.TabIndex = 3;
            this.lblReportExpenses.Text = "$0.00";
            
            // lblSavingsTitle
            this.lblSavingsTitle.AutoSize = true;
            this.lblSavingsTitle.Font = new Font("Segoe UI", 9F);
            this.lblSavingsTitle.Location = new Point(480, 15);
            this.lblSavingsTitle.Name = "lblSavingsTitle";
            this.lblSavingsTitle.Size = new Size(85, 20);
            this.lblSavingsTitle.TabIndex = 4;
            this.lblSavingsTitle.Text = "Net Savings";
            
            // lblReportSavings
            this.lblReportSavings.AutoSize = true;
            this.lblReportSavings.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblReportSavings.ForeColor = Color.Green;
            this.lblReportSavings.Location = new Point(480, 45);
            this.lblReportSavings.Name = "lblReportSavings";
            this.lblReportSavings.Size = new Size(80, 32);
            this.lblReportSavings.TabIndex = 5;
            this.lblReportSavings.Text = "$0.00";
            
            // lblCategoryTitle
            this.lblCategoryTitle.AutoSize = true;
            this.lblCategoryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblCategoryTitle.Location = new Point(20, 190);
            this.lblCategoryTitle.Name = "lblCategoryTitle";
            this.lblCategoryTitle.Size = new Size(234, 25);
            this.lblCategoryTitle.TabIndex = 2;
            this.lblCategoryTitle.Text = "Expenses by Category";
            
            // lstCategoryBreakdown
            this.lstCategoryBreakdown.Font = new Font("Consolas", 10F);
            this.lstCategoryBreakdown.FormattingEnabled = true;
            this.lstCategoryBreakdown.ItemHeight = 20;
            this.lstCategoryBreakdown.Location = new Point(20, 225);
            this.lstCategoryBreakdown.Name = "lstCategoryBreakdown";
            this.lstCategoryBreakdown.Size = new Size(660, 184);
            this.lstCategoryBreakdown.TabIndex = 3;
            
            // pnlMonthly
            this.pnlMonthly.BackColor = Color.FromArgb(240, 240, 240);
            this.pnlMonthly.BorderStyle = BorderStyle.FixedSingle;
            this.pnlMonthly.Controls.Add(this.lblMonthlyTitle);
            this.pnlMonthly.Controls.Add(this.lblMonthlyIncomeLabel);
            this.pnlMonthly.Controls.Add(this.lblMonthlyIncome);
            this.pnlMonthly.Controls.Add(this.lblMonthlyExpensesLabel);
            this.pnlMonthly.Controls.Add(this.lblMonthlyExpenses);
            this.pnlMonthly.Location = new Point(20, 425);
            this.pnlMonthly.Name = "pnlMonthly";
            this.pnlMonthly.Size = new Size(660, 90);
            this.pnlMonthly.TabIndex = 4;
            
            // lblMonthlyTitle
            this.lblMonthlyTitle.AutoSize = true;
            this.lblMonthlyTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblMonthlyTitle.Location = new Point(20, 10);
            this.lblMonthlyTitle.Name = "lblMonthlyTitle";
            this.lblMonthlyTitle.Size = new Size(175, 23);
            this.lblMonthlyTitle.TabIndex = 0;
            this.lblMonthlyTitle.Text = "Last 30 Days Activity";
            
            // lblMonthlyIncomeLabel
            this.lblMonthlyIncomeLabel.AutoSize = true;
            this.lblMonthlyIncomeLabel.Location = new Point(20, 45);
            this.lblMonthlyIncomeLabel.Name = "lblMonthlyIncomeLabel";
            this.lblMonthlyIncomeLabel.Size = new Size(63, 20);
            this.lblMonthlyIncomeLabel.TabIndex = 1;
            this.lblMonthlyIncomeLabel.Text = "Income:";
            
            // lblMonthlyIncome
            this.lblMonthlyIncome.AutoSize = true;
            this.lblMonthlyIncome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblMonthlyIncome.ForeColor = Color.Green;
            this.lblMonthlyIncome.Location = new Point(100, 43);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new Size(58, 23);
            this.lblMonthlyIncome.TabIndex = 2;
            this.lblMonthlyIncome.Text = "$0.00";
            
            // lblMonthlyExpensesLabel
            this.lblMonthlyExpensesLabel.AutoSize = true;
            this.lblMonthlyExpensesLabel.Location = new Point(350, 45);
            this.lblMonthlyExpensesLabel.Name = "lblMonthlyExpensesLabel";
            this.lblMonthlyExpensesLabel.Size = new Size(74, 20);
            this.lblMonthlyExpensesLabel.TabIndex = 3;
            this.lblMonthlyExpensesLabel.Text = "Expenses:";
            
            // lblMonthlyExpenses
            this.lblMonthlyExpenses.AutoSize = true;
            this.lblMonthlyExpenses.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblMonthlyExpenses.ForeColor = Color.Red;
            this.lblMonthlyExpenses.Location = new Point(440, 43);
            this.lblMonthlyExpenses.Name = "lblMonthlyExpenses";
            this.lblMonthlyExpenses.Size = new Size(58, 23);
            this.lblMonthlyExpenses.TabIndex = 4;
            this.lblMonthlyExpenses.Text = "$0.00";
            
            // btnExport
            this.btnExport.BackColor = Color.FromArgb(0, 123, 255);
            this.btnExport.FlatStyle = FlatStyle.Flat;
            this.btnExport.ForeColor = Color.White;
            this.btnExport.Location = new Point(20, 535);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new Size(320, 45);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "📄 Export Report";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new EventHandler(this.btnExport_Click);
            
            // btnClose
            this.btnClose.BackColor = Color.FromArgb(108, 117, 125);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(360, 535);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(320, 45);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);
            
            // ReportForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(700, 600);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.pnlMonthly);
            this.Controls.Add(this.lstCategoryBreakdown);
            this.Controls.Add(this.lblCategoryTitle);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ReportForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Financial Reports";
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.pnlMonthly.ResumeLayout(false);
            this.pnlMonthly.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
