using MVCWebAppSP2019Group6.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.ViewModels
{
    public class SearchDetailViewModel
    {
        
        public int? TicketID { get; set; }
        public int? IssueID { get; set; }
        public int? StaffID { get; set; }
        public string Complexity { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartSearchDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndSearchDate { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan EstimatedTime { get; set; }
        [DataType(DataType.Time)]
        public TimeSpan ActualTime { get; set; }
    }
}
