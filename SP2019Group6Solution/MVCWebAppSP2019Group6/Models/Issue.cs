using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Issue
    {
        [Key]
        public int IssueID { get; set; }

        public string IssueType { get; set; }

        public string Status { get; set; }
        public string Complexity { get; set; }
        public string ActualTime { get; set; }
        public string EstimatedTime { get; set; }
        public int TicketID { get; set; }
        [ForeignKey("TicketID")]

        public Ticket Tickets { get; set; }
		//Nick - Shouldn't this be --> public Ticket Ticket {get;set;}?
    }
}
