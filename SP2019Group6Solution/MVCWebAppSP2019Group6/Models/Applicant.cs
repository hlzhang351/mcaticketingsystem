using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
	public class Applicant
	{
		[Key]
		public int AppID { get; set; }

		public int RecruiterID { get; set; }
		[ForeignKey("RecruiterID")]
		public Recruiter Recruiter { get; set; }
		public string AppFirstName { get; set; }
		public string AppLastName { get; set; }
		public string AppAddress { get; set; }


	}
}
