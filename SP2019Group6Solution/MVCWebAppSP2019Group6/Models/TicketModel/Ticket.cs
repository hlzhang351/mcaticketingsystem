using Microsoft.AspNetCore.Identity;
using MVCWebAppSP2019Group6.Models;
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
        public Ticket()
        {
            this.DetailList = new List<Detail>();
            this.StartDate = DateTime.Now;
            this.EndDate = DateTime.Now;
        }

        [Key]
        public int TicketID { get; set; }
        public string IssueType { get; set; }
        [Required(ErrorMessage = "Need to provide issue type")]
        public string Note { get; set; }
        [Required(ErrorMessage = "Need to provide a Note")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        //public int DetailID { get; set; }
        //[ForeignKey("DetailID")]
        //public Detail Detail { get; set; }
        public List<Detail> DetailList { get; set; }

        public string StaffID { get; set; }

        [ForeignKey("StaffID")]

        public Staff Staff { get; set; }

        public string ITID { get; set; }

        [ForeignKey("ITID")]

        public IT IT { get; set; }

        public void addDetail(Detail detail)
        {
            DetailList.Add(detail);

        }

        //public virtual ApplicationUser UserProfile { get; set; }
        //public string ApplicationUserId { get; set; }
        //[ForeignKey("ApplicationUserId")]
        //public ApplicationUser ApplicationUser { get; set; }


    }
}
