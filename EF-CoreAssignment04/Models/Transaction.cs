using System;
using System.Collections.Generic;
using System.Text;

namespace EF_CoreAssignment04.Models
{
    public enum TransactionType
    {
        Deposit = 1,
        Withdrawal = 2,
        Transfer = 3
    }

    public class Transaction
    {
        public int Id { get; set; }
        public string TransactionNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Note { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;
    }
}
