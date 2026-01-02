using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalBank.DataAccess.Models
{
    internal class TransactionBankAccount
    {
        public int TransactionId { get; set;  }
        public int SendingBankAccountId {get; set;  }
        public int ReceivingBankAccountId {get;set; }

    }
}
