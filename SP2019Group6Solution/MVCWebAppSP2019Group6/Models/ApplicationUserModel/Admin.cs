using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Admin : ApplicationUser
    {
        public string AdminID { get; set; }
        public Admin()
        {

        }
        public Admin(string firstname, string lastname, string email, string phone, string password) : base(firstname, lastname, email, phone, password)
        {
        }
    }
}