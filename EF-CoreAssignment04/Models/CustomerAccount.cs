using System;
using System.Collections.Generic;
using System.Text;

namespace EF_CoreAssignment04.Models
{
    public enum OwnershipType
    {
        Primary = 1,
        CoHolder = 2
    }

    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public OwnershipType OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}
