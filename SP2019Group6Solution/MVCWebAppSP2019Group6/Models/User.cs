using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
	public class User
	{
		[Key]
		public int UserID { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public int Phone { get; set; }
		public string Email { get; set; }
	}
}
