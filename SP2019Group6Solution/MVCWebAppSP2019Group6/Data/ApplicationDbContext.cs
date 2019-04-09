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

        DbSet<Staff> Staffs { get; set; }
        DbSet<Ticket> Tickets { get; set; }
        DbSet<IssuedBy> IssuedBys { get; set; }
        DbSet<Issue> Issues { get; set; }
    }
}
