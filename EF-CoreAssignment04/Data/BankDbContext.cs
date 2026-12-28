using EF_CoreAssignment04.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace EF_CoreAssignment04.Data
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>(e =>
            {
                e.HasKey(b => b.Id);
                e.Property(b => b.Code).IsRequired().HasMaxLength(20);
                e.Property(b => b.Name).IsRequired().HasMaxLength(100);
                e.Property(b => b.Address).HasMaxLength(200);
                e.Property(b => b.PhoneNumber).HasMaxLength(20);
                e.HasIndex(b => b.Code).IsUnique();
            });

            modelBuilder.Entity<Manager>(e =>
            {
                e.HasKey(m => m.Id);
                e.Property(m => m.FullName).IsRequired().HasMaxLength(100);
                e.Property(m => m.Email).HasMaxLength(100);
                e.Property(m => m.PhoneNumber).HasMaxLength(20);

                e.HasOne(m => m.Branch)
                    .WithOne(b => b.Manager)
                    .HasForeignKey<Manager>(m => m.BranchId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Customer>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.FullName).IsRequired().HasMaxLength(100);
                e.Property(c => c.NationalId).IsRequired().HasMaxLength(20);
                e.Property(c => c.Email).HasMaxLength(100);
                e.Property(c => c.PhoneNumber).HasMaxLength(20);
                e.Property(c => c.Address).HasMaxLength(200);
                e.HasIndex(c => c.NationalId).IsUnique();
            });

            modelBuilder.Entity<Account>(e =>
            {
                e.HasKey(a => a.Id);
                e.Property(a => a.AccountNumber).IsRequired().HasMaxLength(30);
                e.Property(a => a.CurrentBalance).HasColumnType("decimal(18,2)");
                e.HasIndex(a => a.AccountNumber).IsUnique();

                e.HasOne(a => a.Branch)
                    .WithMany(b => b.Accounts)
                    .HasForeignKey(a => a.BranchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CustomerAccount>(e =>
            {
                e.HasKey(ca => new { ca.CustomerId, ca.AccountId });

                e.HasOne(ca => ca.Customer)
                    .WithMany(c => c.CustomerAccounts)
                    .HasForeignKey(ca => ca.CustomerId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(ca => ca.Account)
                    .WithMany(a => a.CustomerAccounts)
                    .HasForeignKey(ca => ca.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Transaction>(e =>
            {
                e.HasKey(t => t.Id);
                e.Property(t => t.TransactionNumber).IsRequired().HasMaxLength(30);
                e.Property(t => t.Amount).HasColumnType("decimal(18,2)");
                e.Property(t => t.Note).HasMaxLength(500);

                e.HasOne(t => t.Account)
                    .WithMany(a => a.Transactions)
                    .HasForeignKey(t => t.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
