using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MVCWebAppSP2019Group6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Data
{
    public class DbInitializer
    {
        public async static Task Initialize(IServiceProvider services)
        {
            ApplicationDbContext database = services.GetRequiredService<ApplicationDbContext>();
            UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            string roleIT = "IT";
            string roleStaff = "Staff";

            if (!database.Roles.Any())
            {
                IdentityRole role = new IdentityRole(roleIT);
                //database.Roles.Add(role); Don't do this
                await roleManager.CreateAsync(role);

                role = new IdentityRole(roleStaff);
                //database.Roles.Add(role); Don't do this
                await roleManager.CreateAsync(role);

                database.SaveChanges();
            }

            if (!database.ApplicationUsers.Any())
            {
                ApplicationUser applicationUser = new ApplicationUser("Test", "IT1", "MCAIT@gmail.com", "304-000-0001", "TestIT1");
                await userManager.CreateAsync(applicationUser);

                await userManager.AddToRoleAsync(applicationUser, roleIT);

                applicationUser = new ApplicationUser("Test", "Staff1", "MCAStaff@gmail.com", "304-000-0002", "TestStaff1");
                await userManager.CreateAsync(applicationUser);

                await userManager.AddToRoleAsync(applicationUser, roleStaff);

                //database.ApplicationUsers.Add(applicationUser);
                //database.SaveChanges();


            }


            if (!database.Staffs.Any())
            {
                Staff staff
                    = new Staff
                    {
                        StaffRole = "Mentor"
                    };
                database.Staffs.Add(staff);

                staff
                    = new Staff
                    {

                        StaffRole = "Recruiter"
                    };
                database.Staffs.Add(staff);

                staff
                    = new Staff
                    {
                        StaffRole = "Recruiter"
                    };
                database.Staffs.Add(staff);

                staff
                    = new Staff
                    {
                        StaffRole = "Mentor"
                    };
                database.Staffs.Add(staff);
                database.SaveChanges();
            }

            if (!database.Issues.Any())
            {
                Issue issue
                    = new Issue
                    {

                        IssueType = "Software",
                    };
                database.Issues.Add(issue);

                issue
                    = new Issue
                    {
                        IssueType = "Hardware",
                    };
                database.Issues.Add(issue);
                database.SaveChanges();
            }


            if (!database.Tickets.Any())
            {
                Ticket ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 1, 1),
                        EndDate = new DateTime(2019, 1, 2),
                        Note = "Computer is slow after installing McAfee software.",
                        StaffID = 1,
                        IssueID = 1
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 2, 17),
                        EndDate = new DateTime(2019, 2, 20),
                        Note = "Application is being wonky and laggy.",
                        StaffID = 2,
                        IssueID = 1
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 1, 18),
                        EndDate = new DateTime(2019, 2, 2),
                        Note = "Battery is not holding charge",
                        StaffID = 3,
                        IssueID = 2
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 3, 1),
                        EndDate = new DateTime(2019, 3, 7),
                        Note = "Screen freezes ever so often",
                        StaffID = 4,
                        IssueID = 2
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2018, 12, 4),
                        EndDate = new DateTime(2019, 1, 4),
                        Note = "Water Damage. Spilled Coffee on it.",
                        StaffID = 2,
                        IssueID = 2
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 3, 1),
                        EndDate = new DateTime(2019, 3, 9),
                        Note = "Cannot connect to Wi-Fi",
                        StaffID = 4,
                        IssueID = 2
                    };
                database.Tickets.Add(ticket);

                database.SaveChanges();

            }


            if (!database.Details.Any())
            {
                Detail detail
                    = new Detail
                    {
                        Status = "Finished",
                        Complexity = "Easy",
                        ActualTime = new TimeSpan(00, 30, 00),
                        EstimatedTime = new TimeSpan(00, 20, 00),
                        TicketID = 1
                    };
                database.Details.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "Finished",
                        Complexity = "Easy",
                        ActualTime = new TimeSpan(00, 30, 00),
                        EstimatedTime = new TimeSpan(00, 20, 00),
                        TicketID = 2
                    };
                database.Details.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "In Progress",
                        Complexity = "Easy",
                        ActualTime = new TimeSpan(01, 00, 00),
                        EstimatedTime = new TimeSpan(00, 30, 00),
                        TicketID = 3
                    };
                database.Details.Add(detail);

                detail
                    = new Detail
                    {
                            Status = "In Progress",
                            Complexity = "Intermediate",
                            ActualTime = new TimeSpan(01, 00, 00),
                            EstimatedTime = new TimeSpan(00, 30, 00),
                            TicketID = 4
                        };
                database.Details.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "Ordering Part",
                        Complexity = "Easy",
                        ActualTime = new TimeSpan(01, 00, 00),
                        EstimatedTime = new TimeSpan(02, 00, 00),
                        TicketID = 5
                    };
                database.Details.Add(detail);

                detail
                    = new Detail
                    {
                            Status = "In Progress",
                            Complexity = "Easy",
                            ActualTime = new TimeSpan(01, 00, 00),
                            EstimatedTime = new TimeSpan(02, 00, 00),
                            TicketID = 6
                        };
                database.Details.Add(detail);
                database.SaveChanges();
            }

            if (!database.IssuedBys.Any())
            {

                IssuedBy issuedBy = new IssuedBy
                {
                    StaffID = 3,
                    TicketID = 3,

                };

                database.IssuedBys.Add(issuedBy);

                issuedBy = new IssuedBy
                {
                    StaffID = 4,
                    TicketID = 2,


                };
                database.IssuedBys.Add(issuedBy);
                issuedBy = new IssuedBy
                {
                    StaffID = 1,
                    TicketID = 1,


                };
                database.IssuedBys.Add(issuedBy);
                issuedBy = new IssuedBy
                {
                    StaffID = 2,
                    TicketID = 2,


                };
                database.IssuedBys.Add(issuedBy);
                issuedBy = new IssuedBy
                {
                    StaffID = 1,
                    TicketID = 5,


                };
                database.IssuedBys.Add(issuedBy);
                issuedBy = new IssuedBy
                {
                    StaffID = 3,
                    TicketID = 4,


                };
                database.IssuedBys.Add(issuedBy);
                database.SaveChanges();
            }


            //everyone does initializer for their assigned class
            //Nick -- Ticket
            //Rachel -- Staff
            //Helen -- Issue
            //Grace -- IssuedBy

        }

    
    }
}