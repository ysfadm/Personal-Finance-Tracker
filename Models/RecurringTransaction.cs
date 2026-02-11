namespace Personal_Finance_Tracker.Models
{
    public class RecurringTransaction
    {
        public int RecurringId { get; set; }
        public int UserId { get; set; }
        public string Type { get; set; } // "Income" or "Expense"
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string Frequency { get; set; } // "Daily", "Weekly", "Monthly", "Yearly"
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? LastCreated { get; set; }
        public bool IsActive { get; set; }
    }
}
