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

        [DataType(DataType.Time)]
        public TimeSpan? ActualSearchTime { get; set; }//ACTUAL time instead

        [DataType(DataType.Time)]
        public TimeSpan? EstimatedSearchTime { get; set; }//ESTIMATED time
        public List<Issue> IssueList { get; set; }
    }
}
