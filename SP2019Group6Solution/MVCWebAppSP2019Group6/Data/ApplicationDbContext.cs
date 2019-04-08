using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCWebAppSP2019Group6.Models;

namespace MVCWebAppSP2019Group6.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<IssuedBy> IssuedBys { get; set; }
        public DbSet<Staff> Staffs { get; set; }
		public DbSet<Mentor> Mentors { get; set; }
		public DbSet<Applicant> Applicants { get; set; }
		public DbSet<Recruiter> Recruiters { get; set; }
		public DbSet<AdmittedBy> AdmittedBys { get; set; }
		public DbSet<User> Userss { get; set; }

    }
}
