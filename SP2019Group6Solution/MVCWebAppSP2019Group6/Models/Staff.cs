using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Staff
    {
        [Key]
        public int StaffID { get; set; }
        public string StaffName { get; set; }


       // public List<TicketList> TicketList { get; set; }
    }
}
