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
        public string IssueType { get; set; }
        [Required(ErrorMessage = "Need to provide issue type")]
        public string Note { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "Need to select a start date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        [Required(ErrorMessage = "Need to select a end date")]
        public List<Detail> DetailList { get; set; }
        public List<IssuedBy> StaffThatIssueList { get; set; }
    }
}
