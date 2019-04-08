using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{
	public class AdmittedBy
	{
		[Key]
		public int? AdmittedByID { get; set; }
		public int? RecruiterID { get; set; }
		[ForeignKey("RecruiterID")]
		public Recruiter Recruiter { get; set; }
		public int? ApplicantID { get; set; }
		[ForeignKey("ApplicantID")]
		public Applicant Applicant { get; set; }

	}
}
