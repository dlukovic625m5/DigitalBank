using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Markup;

namespace DigitalBank.DataAccess.Models
{
    internal class Bank
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BankCode {  get; set; }
        public string Address { get; set; }

        public List<BankAccount> BankAccounts { get; set; }


    }
}
