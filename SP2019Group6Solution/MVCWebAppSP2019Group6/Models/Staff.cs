using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Staff: ApplicationUser
    {
        public int TicketID { get; set; }

        [ForeignKey("TicketID")]

        public Ticket Ticket { get; set; }

        public List<Ticket> ticketList { get; set; }
        public Ticket ticket;

        public Staff() { }

        public Staff(string firstname, string lastname, string email, string phone, string password, int ticketID) : base(firstname, lastname, email, phone, password)
        {
            TicketID = ticketID;
        }
    }
}
