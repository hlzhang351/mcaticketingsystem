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
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string StaffRole { get; set; }
        public string Email { get; set; }
        public List<Ticket> Ticket { get; set; }
        public List<IssuedBy> TicketsIssuedByList { get; set; }
    }
}
