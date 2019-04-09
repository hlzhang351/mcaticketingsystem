using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
	public class Recruiter
	{
		public int RecruiterID { get; set; }
		public string RecruiterCounty { get; set; }

		//public class User : Recruiter
		//{
		//	public string FirstName { get; set; }
		//	public string LastName { get; set; }
		//	public int Phone { get; set; }
		//	public string Email { get; set; }
		//}
		List<Applicant> Applicants { get; set; }


	}
}
