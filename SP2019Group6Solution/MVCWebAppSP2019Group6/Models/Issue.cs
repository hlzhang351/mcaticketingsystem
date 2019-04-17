using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
    public class Issue
    {
        [Key]
        public int IssueID { get; set; }
        public string IssueType { get; set; }

        public List<Ticket> Ticket { get; set; }
    }
}
