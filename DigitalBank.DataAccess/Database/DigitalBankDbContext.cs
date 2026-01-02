using DigitalBank.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalBank.DataAccess.Database
{
    internal class DigitalBankDbContext : DbContext
    {
        public DbSet<Bank> Banks { get; set;  }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionBankAccount> TransactionBankAccounts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserBank> UserBanks { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=DigitalBankDB;Trusted_Connection=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bank>()
                .HasMany(b => b.BankAccounts);
            modelBuilder.Entity<BankAccount>()
                .HasOne(ba => ba.User);
            modelBuilder.Entity<BankAccount>()
                .HasOne(ba => ba.Bank)
                .WithMany(b => b.BankAccounts)
                .HasForeignKey(ba => ba.BankId);
            modelBuilder.Entity<BankAccount>()
                .HasOne(ba => ba.Currency);

        }
    }

    
}
