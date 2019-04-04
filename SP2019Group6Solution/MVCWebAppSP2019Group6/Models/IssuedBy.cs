using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class IssuedBy
    {
        [Key]
        public int IssuedByID { get; set; }
        public int TicketID { get; set; }
        public int StaffID { get; set; }

        [ForeignKey("TicketID")]
        public Ticket Ticket { get; set; }

        [ForeignKey("StaffID")]
        public Staff Staff { get; set; }
        //hi
    }
}
