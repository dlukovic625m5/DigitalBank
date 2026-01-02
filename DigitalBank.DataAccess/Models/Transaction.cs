using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalBank.DataAccess.Models
{
    internal class Transaction
    {
        public int Id { get; set; } 
        public int Amount { get; set; } 

        public TransactionType Type { get; set; } 
        public DateTime InsertDate { get; set;  } 
        
    }
}
