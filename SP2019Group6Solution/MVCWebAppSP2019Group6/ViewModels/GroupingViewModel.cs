using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.ViewModels
{
    public class GroupingViewModel
    {
        public string IssueType { get; set; }
        public string Note { get; set; }
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        public string FirstName { get; set; }
        public string Status { get; set; }
        public string Complexity { get; set; }

    }
}
