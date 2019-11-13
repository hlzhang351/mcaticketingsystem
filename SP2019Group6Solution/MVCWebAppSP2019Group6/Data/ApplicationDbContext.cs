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
        public DbSet<Detail> Details { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        public DbSet<IT> ITs { get; set; }

        public DbSet<Staff> Staffs { get; set; }

        public DbSet<Admin> Admins { get; set; }
    }
}
