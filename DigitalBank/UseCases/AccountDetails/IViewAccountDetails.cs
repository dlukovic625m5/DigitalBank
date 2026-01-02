using DigitalBank.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalBank.UseCases.AccountDetails
{
    internal interface IViewAccountDetails
    {
        UserAccountDetails GetUserAccountDetails(); 
    }
}
