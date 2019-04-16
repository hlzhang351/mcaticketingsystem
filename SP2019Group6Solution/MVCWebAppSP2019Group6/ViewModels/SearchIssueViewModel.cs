using MVCWebAppSP2019Group6.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.ViewModels
{
    public class SearchIssueViewModel
    {
        public int? StaffID { get; set; }
        public int? TicketID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartSearchDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndSearchDate { get; set; }
        public List<Ticket> TicketList { get; set; }
        public List<Issue> issueList { get; set; }
    }
}
