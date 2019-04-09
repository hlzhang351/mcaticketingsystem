using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Ticket
    {
        [Key]
        public int TicketID { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string IssueType { get; set; }
        //public string Note { get; set; }
		//This feels unneeded, should be in View?
        //public int? StaffID { get; set; }
        //[ForeignKey("StaffID")]
        //public Staff Staff { get; set; }
        //public List<IssuedBy> TicketsIssusedByList { get; set; }
    }
}
