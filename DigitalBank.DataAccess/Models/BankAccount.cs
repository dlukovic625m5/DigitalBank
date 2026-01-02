using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalBank.DataAccess.Models
{
    internal class BankAccount
    {
        public int Id { get; set; }
        public string Number { get; set;  }
        public int Balance { get; set;  }
        public Bank Bank { get; set; }
        public User User { get; set; }
        public int BankId { get; set; }
        public int UserId { get; set;  }
        public Currency Currency { get; set;  }

        public int CurrencyId { get; set;  }

    }
}
