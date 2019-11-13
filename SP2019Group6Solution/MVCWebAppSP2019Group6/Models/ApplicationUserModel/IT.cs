using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class IT : ApplicationUser
    {

        public List<Ticket> ticketListIT { get; set; }
        public string ITID {get; set;}
        public IT() { }

        public IT(string firstname, string lastname, string email, string phone, string password/*, int ticketID*/) : base(firstname, lastname, email, phone, password)
        {
            ticketListIT = new List<Ticket>();
        }

    }
}
