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
        //public int DetailID { get; set; }

        //[ForeignKey("DetailID")]

        //public Detail Detail { get; set; }

        //public List<Detail> detailList { get; set; }

        //public int TicketID {get; set;}

        //[ForeignKey("TicketID")]

        //public Ticket Ticket { get; set; }

        public List<Ticket> ticketList { get; set; }
        public string ITID {get; set;}
        public IT() { }

        public IT(string firstname, string lastname, string email, string phone, string password/*, int ticketID*/) : base(firstname, lastname, email, phone, password)
        {
            TicketList = ticketList;
        }

    }
}
