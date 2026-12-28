using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace EF_CoreAssignment04.Models
{
    public enum AccountType
    {
        Savings = 1,
        Current = 2,
        Business = 3
    }

    public enum AccountStatus
    {
        Active = 1,
        Closed = 2
    }

    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime OpeningDate { get; set; }
        public AccountStatus AccountStatus { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
