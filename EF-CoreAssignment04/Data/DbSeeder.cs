using EF_CoreAssignment04.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_CoreAssignment04.Data
{
    public static class DbSeeder
    {
        public static void Seed(BankDbContext context)
        {
            if (!context.Branches.Any())
            {
                var branches = new List<Branch>
                {
                    new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "Tahrir Square, Cairo", PhoneNumber = "0223456789" },
                    new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "Corniche Road, Alexandria", PhoneNumber = "0345678901" },
                    new Branch { Code = "GIZ-01", Name = "Giza Branch", Address = "Pyramids Street, Giza", PhoneNumber = "0256789012" }
                };
                context.Branches.AddRange(branches);
                context.SaveChanges();
            }

            if (!context.Managers.Any())
            {
                var cairoBranch = context.Branches.First(b => b.Code == "CAI-01");
                var alexBranch = context.Branches.First(b => b.Code == "ALX-01");

                var managers = new List<Manager>
                {
                    new Manager { FullName = "Ahmed Hassan", Email = "ahmed.hassan@nationalbank.com", PhoneNumber = "01001112223", HireDate = new DateTime(2015, 3, 10), BranchId = cairoBranch.Id },
                    new Manager { FullName = "Sara Mohamed", Email = "sara.mohamed@nationalbank.com", PhoneNumber = "01004445556", HireDate = new DateTime(2018, 7, 22), BranchId = alexBranch.Id }
                };
                context.Managers.AddRange(managers);
                context.SaveChanges();
            }

            if (!context.Customers.Any())
            {
                var customers = new List<Customer>
                {
                    new Customer
                    {
                        FullName = "Ahmed Ali",
                        NationalId = "29801011234567",
                        DateOfBirth = new DateTime(1998, 1, 1),
                        Email = "ahmed.ali@email.com",
                        PhoneNumber = "01112345678",
                        Address = "10 Nile Street, Cairo",
                        CustomerType = CustomerType.Individual
                    },
                    new Customer
                    {
                        FullName = "Nile Trading LLC",
                        NationalId = "30005051234568",
                        DateOfBirth = new DateTime(2000, 5, 5),
                        Email = "info@niletrading.com",
                        PhoneNumber = "01198765432",
                        Address = "25 Corniche Road, Alexandria",
                        CustomerType = CustomerType.Business
                    }
                };
                context.Customers.AddRange(customers);
                context.SaveChanges();
            }

            if (!context.Accounts.Any())
            {
                var cairoBranch = context.Branches.First(b => b.Code == "CAI-01");
                var alexBranch = context.Branches.First(b => b.Code == "ALX-01");

                var accounts = new List<Account>
                {
                    new Account
                    {
                        AccountNumber = "2001-CUR",
                        AccountType = AccountType.Current,
                        CurrentBalance = 15400m,
                        OpeningDate = new DateTime(2020, 6, 15),
                        AccountStatus = AccountStatus.Active,
                        BranchId = cairoBranch.Id
                    },
                    new Account
                    {
                        AccountNumber = "3000-BUS",
                        AccountType = AccountType.Business,
                        CurrentBalance = 120000m,
                        OpeningDate = new DateTime(2019, 9, 1),
                        AccountStatus = AccountStatus.Active,
                        BranchId = alexBranch.Id
                    }
                };
                context.Accounts.AddRange(accounts);
                context.SaveChanges();
            }

            if (!context.CustomerAccounts.Any())
            {
                var ahmedAli = context.Customers.First(c => c.NationalId == "29801011234567");
                var nileTrading = context.Customers.First(c => c.NationalId == "30005051234568");
                var acc1 = context.Accounts.First(a => a.AccountNumber == "2001-CUR");
                var acc2 = context.Accounts.First(a => a.AccountNumber == "3000-BUS");

                var links = new List<CustomerAccount>
                {
                    new CustomerAccount
                    {
                        CustomerId = ahmedAli.Id,
                        AccountId = acc1.Id,
                        OwnershipType = OwnershipType.Primary,
                        OwnershipStartDate = new DateTime(2020, 6, 15),
                        AccountStatus = AccountStatus.Active
                    },
                    new CustomerAccount
                    {
                        CustomerId = nileTrading.Id,
                        AccountId = acc2.Id,
                        OwnershipType = OwnershipType.Primary,
                        OwnershipStartDate = new DateTime(2019, 9, 1),
                        AccountStatus = AccountStatus.Active
                    }
                };
                context.CustomerAccounts.AddRange(links);
                context.SaveChanges();
            }
        }
    }
}
