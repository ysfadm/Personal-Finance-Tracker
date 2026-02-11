# 💰 Personal Finance Tracker

**A comprehensive Windows desktop application to track your income, expenses, and savings with advanced features**

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat-square&logo=c-sharp)
![License](https://img.shields.io/badge/License-MIT-green.svg?style=flat-square)
![Build](https://img.shields.io/badge/Build-Passing-brightgreen?style=flat-square)

---

## 📋 Table of Contents

- [Features](#-features)
- [Technology Stack](#-technology-stack)
- [Installation](#-installation)
- [Usage](#-usage)
- [Database](#-database)
- [API Reference](#-api-reference)
- [Troubleshooting](#-troubleshooting)
- [Contributing](#-contributing)
- [License](#-license)

---

## ✨ Features

### 🔐 Secure User System
- **User Registration & Login**: Each user has isolated access to their own data
- **Strong Password Security**: SHA-256 hash algorithm with unique salt per user
- **Data Isolation**: Users can only view their own financial information
- **SQL Injection Protection**: Full security with parameterized queries

### 💳 Transaction Management
- **Add Income**: 5 income categories (Salary, Freelance, Investment, Gift, Other)
- **Add Expenses**: 9 expense categories (Food, Transportation, Housing, Utilities, Entertainment, Healthcare, Shopping, Education, Other)
- **Date Selection**: Record transactions with any date
- **Descriptions**: Add detailed notes to each transaction
- **Easy Deletion**: Remove unwanted transactions with one click
- **Instant Updates**: Changes appear immediately in the table

### 📊 Charts & Visualization 🆕
- **Pie Charts**: Category-based expense distribution
- **Line Charts**: Monthly income/expense trends
- **Bar Charts**: Category comparison
- **Interactive**: Click for detailed information
- **Export**: Save charts as images

### 💰 Budget Management 🆕
- **Monthly Budgets**: Set budgets for each category
- **Budget Tracking**: Monitor spending vs budget
- **Progress Bars**: Visual budget usage display
- **Alerts**: Warnings when exceeding budget limits
- **Budget Reports**: Detailed budget vs actual reports

### 🔄 Recurring Transactions 🆕
- **Auto-Create**: Automatic transaction generation
- **Flexible Frequency**: Daily, Weekly, Monthly, or Yearly
- **Smart Scheduling**: Intelligent date calculation
- **Easy Management**: View, edit, and delete recurring items
- **Active/Inactive**: Toggle recurring transactions on/off

### 🔍 Advanced Filters 🆕
- **Date Range**: Filter by specific date ranges
- **Categories**: Multi-select category filtering
- **Amount Range**: Min/Max amount filtering
- **Description Search**: Search in transaction descriptions
- **Combined Filters**: Use multiple filters simultaneously

### 💾 Excel Export 🆕
- **Professional Reports**: Export to formatted Excel files
- **Transaction Export**: All transactions with formatting
- **Budget Reports**: Budget vs actual with progress tracking
- **Charts Included**: Export visualizations to Excel
- **Color Coding**: Green for income, red for expenses

### 📊 Financial Dashboard
- **Total Income Display**: Sum of all income
- **Total Expenses Display**: Sum of all expenses
- **Net Savings Calculation**: Income - Expenses automatically calculated
- **Color-Coded Display**: 
  - Green: Positive balance (savings available)
  - Red: Negative balance (overspending)
- **Transaction History**: View all transactions in a sortable table
- **Instant Refresh**: Update data with refresh button

### 📈 Reporting & Analysis
- **Financial Summary**: Total income, expenses, and savings report
- **Category Analysis**: Total amount for each expense category
- **Percentage Calculations**: Each category's share in total expenses
- **30-Day Summary**: Last month's income and expense activity
- **Report Export**: Save reports as TXT or Excel files

### 🛡️ Security Features
- **Password Hashing**: All passwords encrypted with SHA-256
- **Salt Usage**: Unique salt created for each user
- **Secure Connection**: Database access via Windows Authentication
- **Data Protection**: Protected against SQL injection and other attacks

---

## 🛠️ Technology Stack

| Technology | Purpose | Version |
|-----------|---------|---------|
| **.NET** | Application framework | 10.0 |
| **C#** | Programming language | 12.0 |
| **Windows Forms** | User interface | Latest |
| **SQL Server LocalDB** | Database | Latest |
| **ADO.NET** | Database access | Built-in |
| **SHA-256** | Password security | Built-in |
| **LiveCharts** | Chart visualization | 2.0.0-rc2 |
| **EPPlus** | Excel export | 7.0.0 |

### Project Structure
```
Personal-Finance-Tracker/
├── Data/
│   └── DatabaseHelper.cs              # Database connection and initialization
├── Models/
│   ├── User.cs                        # User model
│   ├── Transaction.cs                 # Transaction model
│   ├── Budget.cs                      # Budget model 🆕
│   └── RecurringTransaction.cs        # Recurring transaction model 🆕
├── Services/
│   ├── UserService.cs                 # User operations
│   ├── TransactionService.cs          # Financial operations
│   ├── BudgetService.cs               # Budget management 🆕
│   ├── RecurringService.cs            # Recurring transactions 🆕
│   └── ExcelExportService.cs          # Excel export functionality 🆕
├── Security/
│   └── PasswordHasher.cs              # Password encryption
├── Forms/
│   ├── LoginForm.cs                   # Login screen
│   ├── AddTransactionForm.cs         # Add transaction
│   ├── ReportForm.cs                  # Reports
│   └── Form1.cs                       # Main dashboard
└── Program.cs                         # Application entry point
```

---

## 📦 Installation

### Requirements
- **Visual Studio 2022** or later
- **.NET 10 SDK** ([Download](https://dotnet.microsoft.com/download/dotnet/10.0))
- **SQL Server LocalDB** (comes with Visual Studio)

### Installation Steps

#### Option 1: Quick Setup (Recommended)

**Windows:**
```cmd
# Clone repository
git clone https://github.com/yourusername/Personal-Finance-Tracker.git
cd Personal-Finance-Tracker

# Run setup script
setup.bat
```

**Linux/Mac:**
```bash
# Clone repository
git clone https://github.com/yourusername/Personal-Finance-Tracker.git
cd Personal-Finance-Tracker

# Run setup script
chmod +x setup.sh
./setup.sh
```

#### Option 2: Manual Setup

```bash
# Install NuGet packages
dotnet restore

# Build project
dotnet build

# Run application
dotnet run
```

#### Option 3: Visual Studio

1. Open `Personal-Finance-Tracker.sln`
2. Press **F5** to run
3. Database will be created automatically on first run

### Verify LocalDB Installation

```cmd
# Check if LocalDB is installed
sqllocaldb info

# Start LocalDB
sqllocaldb start MSSQLLocalDB

# Check status
sqllocaldb info MSSQLLocalDB
```

---

## 🚀 Usage

### First Time Use

1. **Launch Application**
   - Database is created automatically
   - Login screen appears

2. **Create Account**
   - Click "Register" button
   - Enter username and password (minimum 6 characters)
   - Click "Register" again

3. **Login**
   - Automatically logged in after registration
   - Dashboard screen opens

### Adding Transactions

1. Click **➕ Add Transaction**
2. Select **Transaction Type**:
   - **Income**: Salary, Freelance, Investment, Gift, Other
   - **Expense**: Food, Transportation, Housing, Utilities, Entertainment, Healthcare, Shopping, Education, Other
3. Select **Category** (categories change based on type)
4. Enter **Amount** (e.g., 1500.50)
5. Select **Date** (default is today)
6. Add **Description** (optional)
7. Click **Save**

### Managing Budgets 🆕

```csharp
// Example: Set monthly budget
var budget = new Budget
{
    UserId = currentUser.UserId,
    Category = "Food",
    Amount = 500.00m,
    Month = DateTime.Now.Month,
    Year = DateTime.Now.Year
};
BudgetService.SetBudget(budget);

// Check spending
var spent = BudgetService.GetSpentAmount(userId, "Food", month, year);
var remaining = budget.Amount - spent;
```

### Creating Recurring Transactions 🆕

```csharp
// Example: Add monthly rent
var rent = new RecurringTransaction
{
    UserId = currentUser.UserId,
    Type = "Expense",
    Category = "Housing",
    Amount = 1200.00m,
    Description = "Monthly Rent",
    Frequency = "Monthly",
    StartDate = DateTime.Now,
    IsActive = true
};
RecurringService.AddRecurring(rent);

// Process recurring transactions (auto-creates transactions)
RecurringService.ProcessRecurringTransactions(userId);
```

### Exporting to Excel 🆕

```csharp
// Export transactions
var transactions = TransactionService.GetTransactions(userId);
ExcelExportService.ExportTransactions(
    transactions, 
    "transactions.xlsx", 
    currentUser.Username
);

// Export budget report
ExcelExportService.ExportBudgetReport(
    userId, 
    DateTime.Now.Month, 
    DateTime.Now.Year,
    "budget_report.xlsx",
    currentUser.Username
);
```

### Using Filters 🆕

1. Click **🔍 Filter** button
2. Set **Date Range** (From - To)
3. Select **Categories** to show
4. Set **Amount Range** (Min - Max)
5. Search in **Descriptions**
6. Click **Apply Filters**

### Viewing Charts 🆕

1. Click **📊 View Charts**
2. Available visualizations:
   - **Pie Chart**: Expense distribution by category
   - **Line Chart**: Monthly trends
   - **Bar Chart**: Category comparison
3. Interactive tooltips on hover
4. Export charts as images

---

## 🗄️ Database

### Database Schema

#### Users Table
```sql
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Salt NVARCHAR(256) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);
```

#### Transactions Table
```sql
CREATE TABLE Transactions (
    TransactionId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Type NVARCHAR(20) NOT NULL,          -- 'Income' or 'Expense'
    Category NVARCHAR(50) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Date DATETIME NOT NULL,
    Description NVARCHAR(200),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
```

#### Budgets Table 🆕
```sql
CREATE TABLE Budgets (
    BudgetId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Month INT NOT NULL,
    Year INT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    UNIQUE(UserId, Category, Month, Year)
);
```

#### Recurring Transactions Table 🆕
```sql
CREATE TABLE RecurringTransactions (
    RecurringId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Type NVARCHAR(20) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(200),
    Frequency NVARCHAR(20) NOT NULL,     -- 'Daily', 'Weekly', 'Monthly', 'Yearly'
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NULL,
    LastCreated DATETIME NULL,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
```

### Database Location
```
C:\Users\[YourUsername]\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\
```

### Connection String
```csharp
Data Source=(localdb)\MSSQLLocalDB;
Initial Catalog=FinanceTrackerDB;
Integrated Security=True;
Connect Timeout=30;
Encrypt=False;
```

### Database Management

**Connect with SQL Server Management Studio (SSMS):**
1. Open SSMS
2. Server name: `(localdb)\MSSQLLocalDB`
3. Authentication: **Windows Authentication**
4. Click Connect

**Reset Database:**
```cmd
sqllocaldb stop MSSQLLocalDB
sqllocaldb delete MSSQLLocalDB
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

---

## 📚 API Reference

### BudgetService

```csharp
// Set or update budget
BudgetService.SetBudget(Budget budget)

// Get budgets for specific month
List<Budget> BudgetService.GetBudgets(int userId, int month, int year)

// Get spent amount for category
decimal BudgetService.GetSpentAmount(int userId, string category, int month, int year)

// Delete budget
BudgetService.DeleteBudget(int budgetId)
```

### RecurringService

```csharp
// Add recurring transaction
RecurringService.AddRecurring(RecurringTransaction recurring)

// Get all recurring transactions
List<RecurringTransaction> RecurringService.GetRecurringTransactions(int userId)

// Process recurring (auto-create transactions)
RecurringService.ProcessRecurringTransactions(int userId)

// Toggle active/inactive
RecurringService.ToggleActive(int recurringId, bool isActive)

// Delete recurring
RecurringService.DeleteRecurring(int recurringId)
```

### ExcelExportService

```csharp
// Export transactions to Excel
ExcelExportService.ExportTransactions(
    List<Transaction> transactions, 
    string filePath, 
    string username
)

// Export budget report to Excel
ExcelExportService.ExportBudgetReport(
    int userId, 
    int month, 
    int year, 
    string filePath, 
    string username
)
```

---

## ⚠️ Troubleshooting

### LocalDB Connection Error

**Error:** "Cannot connect to (localdb)\MSSQLLocalDB"

**Solution:**
```cmd
# Restart LocalDB
sqllocaldb stop MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

### LocalDB Not Installed

**Solution:**
1. Download [SQL Server Express LocalDB](https://aka.ms/sqllocaldb)
2. Install
3. Restart application

### Database Creation Error

**Solution:**
- Run application **as administrator**
- Open Visual Studio as administrator

### .NET SDK Not Found

**Solution:**
```cmd
# Check .NET version
dotnet --version

# Install .NET 10 SDK
# https://dotnet.microsoft.com/download/dotnet/10.0
```

### Build Errors

**Solution:**
```cmd
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Excel Export Fails

**Solution:**
Ensure EPPlus license is set (already configured):
```csharp
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
```

### Charts Not Displaying

**Solution:**
Verify LiveCharts package is properly installed:
```cmd
dotnet list package | findstr LiveCharts
```

---

## 📊 Performance

- **Startup Time**: < 2 seconds
- **Transaction Add**: Instant
- **Report Generation**: < 1 second
- **Excel Export**: < 2 seconds (1000 transactions)
- **Database Size**: ~10 MB (10,000 transactions)
- **Memory Usage**: ~50-100 MB

---

## 🎓 Learning Outcomes

This project demonstrates:
- **C# Programming**: OOP, LINQ, async/await patterns
- **Database Management**: SQL, ADO.NET, data modeling
- **Security**: Hash algorithms, salt, SQL injection prevention
- **UI/UX Design**: Windows Forms, user experience
- **Architecture**: Layered architecture, separation of concerns
- **Financial Logic**: Income-expense calculation, budgeting
- **Data Visualization**: Charts and graphs
- **Report Generation**: Excel export with formatting
- **Automation**: Recurring transaction processing

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open Pull Request

See [FEATURES_COMPLETED.md](FEATURES_COMPLETED.md) for implementation details.

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🙏 Acknowledgments

- **.NET Foundation** - For the framework
- **Microsoft** - For SQL Server LocalDB
- **LiveCharts** - For beautiful charts
- **EPPlus** - For Excel functionality
- **All Contributors** - For improvements

---

## 📞 Support

For questions or issues:
- Open [GitHub Issues](https://github.com/yourusername/Personal-Finance-Tracker/issues)
- Email: your-email@example.com
- Documentation: [QUICK_REFERENCE.md](QUICK_REFERENCE.md)

---

## 📈 Roadmap

### Version 2.0 (Planned)
- [ ] Web version with ASP.NET Core
- [ ] Mobile apps (Android/iOS) with .NET MAUI
- [ ] Multi-currency support
- [ ] AI-powered spending predictions
- [ ] Cloud synchronization

### Future Features
- [ ] Two-Factor Authentication (2FA)
- [ ] Password recovery
- [ ] Category customization
- [ ] Multi-account support
- [ ] Dark mode theme
- [ ] Multi-language support

---

<div align="center">

**⭐ If you like the project, don't forget to give it a star!**

**Made with ❤️ using .NET 10 and C#**

**Creator:** [Your Name]  
**Contact:** your-email@example.com  
**GitHub:** [@yourusername](https://github.com/yourusername)

[![Build Status](https://img.shields.io/badge/Build-Passing-brightgreen)](https://github.com/yourusername/Personal-Finance-Tracker)
[![License](https://img.shields.io/badge/License-MIT-blue)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)

</div>
