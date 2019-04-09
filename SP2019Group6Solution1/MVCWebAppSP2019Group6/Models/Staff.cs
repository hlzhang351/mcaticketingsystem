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

		//public class User : Staff
		//{
		//	public string FirstName { get; set; }
		//	public string LastName { get; set; }
		//	public int Phone { get; set; }
		//	public string Email { get; set; }
		//}
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Phone { get; set; }
		public string Email { get; set; }
		public string StaffRole { get; set; }
        //public List<Ticket> Ticket { get; set; }
        //public List<IssuedBy> TicketsIssuedByList { get; set; }
    }


}
