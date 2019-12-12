using MVCWebAppSP2019Group6.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.ViewModels
{
    public class SearchTicketViewModel
    {
        public string StaffID { get; set; }
        public int? TicketID { get; set; }
        public int? DetailID { get; set; }
        public TimeSpan EstimatedTime { get; set; }
        public string IssueType { get; set; }
        [DataType(DataType.Date)]
        public DateTime? StartSearchDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime? EndSearchDate { get; set; }
        public string Status { get; set; }
        public string Complexity { get; set; }
        public List<Ticket> TicketList { get; set; }
        public List<Detail> DetaiList { get; set; }
        public List<GroupingViewModel> GroupingByStaffAndTicket { get; set; }

        public List<ApplicationUser> ApplicationUserList { get; set; }
    }
}
