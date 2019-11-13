using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Staff : ApplicationUser
    {
        public string StaffID { get; set; }
        public List<Ticket> ticketListStaff { get; set; }
        public Staff() { }

        public Staff(string firstname, string lastname, string email, string phone, string password) : base(firstname, lastname, email, phone, password)
        {
            ticketListStaff = new List<Ticket>();
        }
    }
}
