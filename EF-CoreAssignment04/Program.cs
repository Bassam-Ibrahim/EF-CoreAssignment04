using EF_CoreAssignment04.Data;
using EF_CoreAssignment04.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_CoreAssignment04
{
    internal class Program
    {
        private static BankDbContext context = null!;

        static void Main()
        {
            using (context = new BankDbContext())
            {
                context.Database.Migrate();
                DbSeeder.Seed(context);

                bool running = true;
                while (running)
                {
                    ShowMenu();
                    switch ((Console.ReadLine() ?? "").Trim())
                    {
                        case "1": AddNewCustomer(); break;
                        case "2": OpenNewAccount(); break;
                        case "3": UpdateAccountStatus(); break;
                        case "4": RemoveAccountFromCustomer(); break;
                        case "5": ListAllCustomers(); break;
                        case "0": running = false; Console.WriteLine("Goodbye!"); break;
                        default: Console.WriteLine("Invalid choice. Please try again."); Pause(); break;
                    }
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("======================================================");
            Console.WriteLine("     National Bank - Management");
            Console.WriteLine("======================================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("------------------------------------------------------");
            Console.Write("  Enter choice: ");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press any key to return to the menu...");
            Console.ReadKey(true);
        }

        static string ReadText(string prompt, Func<string, bool>? validate = null, string? error = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(input) && (validate == null || validate(input)))
                    return input;
                Console.WriteLine(error ?? "Input cannot be empty. Please try again.");
            }
        }

        static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Invalid number. Enter a value between {min} and {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime value))
                    return value;
                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.");
            }
        }

        static void AddNewCustomer()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Customer ---");

            string fullName = ReadText("Full Name          : ");
            string nationalId = ReadText("National ID        : ");

            if (context.Customers.Any(c => c.NationalId == nationalId))
            {
                Console.WriteLine("A customer with this National ID already exists.");
                Pause();
                return;
            }

            DateTime dob = ReadDate("Date of Birth    : (yyyy-MM-dd) ");
            string email = ReadText("Email             : ", e => e.Contains("@"), "Invalid email. Must contain '@'.");
            string phone = ReadText("Phone             : ");
            string address = ReadText("Address          : ");

            Console.WriteLine("Customer Type:");
            Console.WriteLine("    1) Individual");
            Console.WriteLine("    2) Business");
            int typeChoice = ReadInt("Choice: ", 1, 2);

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = (CustomerType)typeChoice
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
            Pause();
        }

        static void OpenNewAccount()
        {
            Console.Clear();
            Console.WriteLine("--- Open New Account ---");

            string accountNumber = ReadText("Account Number : ");
            if (context.Accounts.Any(a => a.AccountNumber == accountNumber))
            {
                Console.WriteLine("An account with this number already exists.");
                Pause();
                return;
            }

            Console.WriteLine("Account Type:");
            Console.WriteLine("    1) Savings");
            Console.WriteLine("    2) Current");
            Console.WriteLine("    3) Business");
            int accTypeChoice = ReadInt("Choice: ", 1, 3);

            string branchCode = ReadText("Branch Code    : ");
            int customerId = ReadInt("Customer Id    : ");

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("    1) Primary");
            Console.WriteLine("    2) CoHolder");
            int roleChoice = ReadInt("Choice: ", 1, 2);

            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

            var branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch == null)
            {
                Console.WriteLine($"Branch '{branchCode}' not found.");
                Pause();
                return;
            }

            var customer = context.Customers.Find(customerId);
            if (customer == null)
            {
                Console.WriteLine($"Customer #{customerId} not found.");
                Pause();
                return;
            }

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = (AccountType)accTypeChoice,
                CurrentBalance = 0m,
                OpeningDate = DateTime.Now,
                AccountStatus = AccountStatus.Active,
                BranchId = branch.Id
            };

            context.Accounts.Add(account);
            context.SaveChanges();

            context.CustomerAccounts.Add(new CustomerAccount
            {
                CustomerId = customer.Id,
                AccountId = account.Id,
                OwnershipType = (OwnershipType)roleChoice,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            });
            context.SaveChanges();

            string roleName = roleChoice == 1 ? "Primary" : "CoHolder";
            Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {roleName} owner.");
            Pause();
        }

        static void UpdateAccountStatus()
        {
            Console.Clear();
            Console.WriteLine("--- Update Account Status ---");

            string accountNumber = ReadText("Account Number : ");
            int customerId = ReadInt("Customer Id : ");

            Console.WriteLine("New Status:");
            Console.WriteLine("    1) Active");
            Console.WriteLine("    2) Closed");
            int statusChoice = ReadInt("Choice: ", 1, 2);

            var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
            if (account == null)
            {
                Console.WriteLine($"Account '{accountNumber}' not found.");
                Pause();
                return;
            }

            var link = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountId == account.Id && ca.CustomerId == customerId);

            if (link == null)
            {
                Console.WriteLine($"No ownership link found between account '{accountNumber}' and customer #{customerId}.");
                Pause();
                return;
            }

            var newStatus = (AccountStatus)statusChoice;
            account.AccountStatus = newStatus;
            link.AccountStatus = newStatus;
            context.SaveChanges();

            Console.WriteLine($"Status updated to {newStatus}.");
            Pause();
        }

        static void RemoveAccountFromCustomer()
        {
            Console.Clear();
            Console.WriteLine("--- Remove Account From Customer ---");

            string accountNumber = ReadText("Account Number : ");
            int customerId = ReadInt("Customer Id      : ");

            var account = context.Accounts
                .Include(a => a.CustomerAccounts)
                .FirstOrDefault(a => a.AccountNumber == accountNumber);

            if (account == null)
            {
                Console.WriteLine($"Account '{accountNumber}' not found.");
                Pause();
                return;
            }

            var link = account.CustomerAccounts.FirstOrDefault(ca => ca.CustomerId == customerId);
            if (link == null)
            {
                Console.WriteLine($"No ownership link found between account '{accountNumber}' and customer #{customerId}.");
                Pause();
                return;
            }

            context.CustomerAccounts.Remove(link);
            context.SaveChanges();

            Console.WriteLine();
            Console.WriteLine("Ownership link deleted.");

            if (account.CustomerAccounts.Count == 0)
            {
                context.Accounts.Remove(account);
                context.SaveChanges();
                Console.WriteLine($"That was the last owner - account '{accountNumber}' was also removed.");
            }

            Console.WriteLine();
            Pause();
        }

        static void ListAllCustomers()
        {
            Console.Clear();
            Console.WriteLine("--- All Customers ---");

            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("    (no Accounts)");
                }
                else
                {
                    foreach (var ca in customer.CustomerAccounts)
                    {
                        var acc = ca.Account;
                        Console.WriteLine(
                            $"    {acc.AccountNumber} {acc.AccountType} Balance: {acc.CurrentBalance:N2} {ca.OwnershipType} {ca.AccountStatus} @ {acc.Branch.Name}");
                    }
                }
            }

        }
    }
}