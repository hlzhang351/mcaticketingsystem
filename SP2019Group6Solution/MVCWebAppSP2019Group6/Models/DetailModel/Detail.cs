using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Detail
    {
        [Key]
        public int DetailID { get; set; }
        public string Status { get; set; }
        public string Complexity { get; set; }
        public TimeSpan ActualTime { get; set; }
        public TimeSpan EstimatedTime { get; set; }
        public int TicketID { get; set; }
        [ForeignKey("TicketID")]
        public Ticket Ticket { get; set; }
        //[Required]
        //public string ITID { get; set; }
        //[ForeignKey("ITID")]
        //public IT IT { get; set; }
        //public ApplicationUser ApplicationUser { get; set; }


    }
}
