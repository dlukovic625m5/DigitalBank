using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalBank.DataAccess.Models
{
    internal class Currency
    {
        public int Id { get; set; }
        public string DisplayName { get; set;  }
        public string Code { get; set;  }
    }
}
