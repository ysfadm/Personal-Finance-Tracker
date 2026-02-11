using OfficeOpenXml;
using OfficeOpenXml.Style;
using Personal_Finance_Tracker.Models;
using System.Drawing;

namespace Personal_Finance_Tracker.Services
{
    public class ExcelExportService
    {
        static ExcelExportService()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public static void ExportTransactions(List<Transaction> transactions, string filePath, string username)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Transactions");

                worksheet.Cells["A1"].Value = "Personal Finance Tracker - Transaction Report";
                worksheet.Cells["A1:F1"].Merge = true;
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                worksheet.Cells["A2"].Value = $"User: {username}";
                worksheet.Cells["A2:F2"].Merge = true;
                worksheet.Cells["A3"].Value = $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}";
                worksheet.Cells["A3:F3"].Merge = true;

                worksheet.Cells["A5"].Value = "Date";
                worksheet.Cells["B5"].Value = "Type";
                worksheet.Cells["C5"].Value = "Category";
                worksheet.Cells["D5"].Value = "Amount";
                worksheet.Cells["E5"].Value = "Description";

                using (var range = worksheet.Cells["A5:E5"])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                    range.Style.Border.BorderAround(ExcelBorderStyle.Thick);
                }

                int row = 6;
                foreach (var transaction in transactions)
                {
                    worksheet.Cells[row, 1].Value = transaction.Date.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 2].Value = transaction.Type;
                    worksheet.Cells[row, 3].Value = transaction.Category;
                    worksheet.Cells[row, 4].Value = transaction.Amount;
                    worksheet.Cells[row, 4].Style.Numberformat.Format = "$#,##0.00";
                    worksheet.Cells[row, 5].Value = transaction.Description;

                    if (transaction.Type == "Income")
                    {
                        worksheet.Cells[row, 4].Style.Font.Color.SetColor(Color.Green);
                    }
                    else
                    {
                        worksheet.Cells[row, 4].Style.Font.Color.SetColor(Color.Red);
                    }

                    row++;
                }

                var totalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
                var totalExpenses = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);
                var netSavings = totalIncome - totalExpenses;

                row += 2;
                worksheet.Cells[row, 3].Value = "Total Income:";
                worksheet.Cells[row, 4].Value = totalIncome;
                worksheet.Cells[row, 4].Style.Numberformat.Format = "$#,##0.00";
                worksheet.Cells[row, 4].Style.Font.Bold = true;
                worksheet.Cells[row, 4].Style.Font.Color.SetColor(Color.Green);

                row++;
                worksheet.Cells[row, 3].Value = "Total Expenses:";
                worksheet.Cells[row, 4].Value = totalExpenses;
                worksheet.Cells[row, 4].Style.Numberformat.Format = "$#,##0.00";
                worksheet.Cells[row, 4].Style.Font.Bold = true;
                worksheet.Cells[row, 4].Style.Font.Color.SetColor(Color.Red);

                row++;
                worksheet.Cells[row, 3].Value = "Net Savings:";
                worksheet.Cells[row, 4].Value = netSavings;
                worksheet.Cells[row, 4].Style.Numberformat.Format = "$#,##0.00";
                worksheet.Cells[row, 4].Style.Font.Bold = true;
                worksheet.Cells[row, 4].Style.Font.Color.SetColor(netSavings >= 0 ? Color.Green : Color.Red);

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                package.SaveAs(new FileInfo(filePath));
            }
        }

        public static void ExportBudgetReport(int userId, int month, int year, string filePath, string username)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Budget Report");

                worksheet.Cells["A1"].Value = $"Budget Report - {month}/{year}";
                worksheet.Cells["A1:E1"].Merge = true;
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                worksheet.Cells["A2"].Value = $"User: {username}";
                worksheet.Cells["A2:E2"].Merge = true;

                worksheet.Cells["A4"].Value = "Category";
                worksheet.Cells["B4"].Value = "Budget";
                worksheet.Cells["C4"].Value = "Spent";
                worksheet.Cells["D4"].Value = "Remaining";
                worksheet.Cells["E4"].Value = "Status";

                using (var range = worksheet.Cells["A4:E4"])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                }

                var budgets = BudgetService.GetBudgets(userId, month, year);
                int row = 5;

                foreach (var budget in budgets)
                {
                    var spent = BudgetService.GetSpentAmount(userId, budget.Category, month, year);
                    var remaining = budget.Amount - spent;
                    var percentage = budget.Amount > 0 ? (spent / budget.Amount) * 100 : 0;

                    worksheet.Cells[row, 1].Value = budget.Category;
                    worksheet.Cells[row, 2].Value = budget.Amount;
                    worksheet.Cells[row, 2].Style.Numberformat.Format = "$#,##0.00";
                    worksheet.Cells[row, 3].Value = spent;
                    worksheet.Cells[row, 3].Style.Numberformat.Format = "$#,##0.00";
                    worksheet.Cells[row, 4].Value = remaining;
                    worksheet.Cells[row, 4].Style.Numberformat.Format = "$#,##0.00";
                    
                    string status = percentage <= 100 ? "✓ On Track" : "⚠ Over Budget";
                    worksheet.Cells[row, 5].Value = status;
                    
                    if (percentage > 100)
                    {
                        using (var range = worksheet.Cells[row, 1, row, 5])
                        {
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.LightPink);
                        }
                    }

                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                package.SaveAs(new FileInfo(filePath));
            }
        }
    }
}
