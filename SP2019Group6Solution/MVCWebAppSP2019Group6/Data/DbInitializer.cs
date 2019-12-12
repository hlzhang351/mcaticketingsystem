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
            ApplicationDbContext database 
                = services.GetRequiredService<ApplicationDbContext>();
            UserManager<ApplicationUser> userManager 
                = services.GetRequiredService<UserManager<ApplicationUser>>();
            RoleManager<IdentityRole> roleManager 
                = services.GetRequiredService<RoleManager<IdentityRole>>();

            string roleIT = "IT";
            string roleStaff = "Staff";
            string roleAdmin = "Admin";

            if (!database.Roles.Any())
            {
                IdentityRole role = new IdentityRole(roleIT);
                //database.Roles.Add(role); Don't do this
                await roleManager.CreateAsync(role);

                role = new IdentityRole(roleStaff);
                //database.Roles.Add(role); Don't do this
                await roleManager.CreateAsync(role);

                role = new IdentityRole(roleAdmin);
                //database.Roles.Add(role); Don't do this
                await roleManager.CreateAsync(role);
            }

            if (!database.ApplicationUsers.Any())
            {

                ApplicationUser applicationUser = new IT("TestIT1FirstName", "TestIT1LastName", "MCAIT1@gmail.com", "304-000-0001", "TestIT1");
                await userManager.CreateAsync(applicationUser);
                applicationUser.EmailConfirmed = true;
                await userManager.AddToRoleAsync(applicationUser, roleIT);

                applicationUser = new IT("TestIT2FirstName", "TestIT2LastName", "MCAIT2@gmail.com", "304-000-0002", "TestIT2");
                await userManager.CreateAsync(applicationUser);
                applicationUser.EmailConfirmed = true;
                await userManager.AddToRoleAsync(applicationUser, roleIT);

                applicationUser = new Staff("TestStaff1FirstName", "TestStaff1LastName", "MCAStaff1@gmail.com", "304-000-0003", "TestStaff1");
                await userManager.CreateAsync(applicationUser);
                applicationUser.EmailConfirmed = true;
                await userManager.AddToRoleAsync(applicationUser, roleStaff);

                applicationUser = new Staff("TestStaff2FirstName", "TestStaff2LastName", "MCAStaff2@gmail.com", "304-000-0004", "TestStaff2");
                await userManager.CreateAsync(applicationUser);
                applicationUser.EmailConfirmed = true;
                await userManager.AddToRoleAsync(applicationUser, roleStaff);

                applicationUser = new Admin("TestAdmin1FirstName", "TestAdmin1LastName", "MCAAdmin1@gmail.com", "304-000-0005", "TestAdmin1");
                await userManager.CreateAsync(applicationUser);
                applicationUser.EmailConfirmed = true;
                await userManager.AddToRoleAsync(applicationUser, roleAdmin);

                applicationUser = new Admin("TestAdmin2FirstName", "TestAdmin2LastName", "MCAAdmin2@gmail.com", "304-000-0006", "TestAdmin2");
                await userManager.CreateAsync(applicationUser);
                applicationUser.EmailConfirmed = true;
                await userManager.AddToRoleAsync(applicationUser, roleAdmin);

                //database.ApplicationUsers.Add(applicationUser);
                //database.SaveChanges();
            }

            if (!database.Tickets.Any())
            {
                string staffID
                    = database.Staffs.Where(a => a.LastName == "TestStaff1LastName")
                    .FirstOrDefault().Id;

                string itID
                    = database.ITs.Where(a => a.LastName == "TestIT1LastName")
                    .FirstOrDefault().Id;

                Ticket ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 1, 1),
                        EndDate = new DateTime(2019, 1, 2),
                        Note = "Computer is slow after installing McAfee software.",
                        IssueType = "Software",
                        StaffID = staffID,
                        ITID = itID
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 2, 17),
                        EndDate = new DateTime(2019, 2, 20),
                        Note = "Application is being wonky and laggy.",
                        IssueType = "Software",
                        StaffID = staffID,
                        ITID = null
                    };
                database.Tickets.Add(ticket);

                staffID
                    = database.Staffs.Where(a => a.LastName == "TestStaff2LastName")
                    .FirstOrDefault().Id;

                itID
                    = database.ITs.Where(a => a.LastName == "TestIT2LastName")
                    .FirstOrDefault().Id;

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 1, 18),
                        EndDate = new DateTime(2019, 2, 2),
                        Note = "Battery is not holding charge",
                        IssueType = "Hardware",
                        StaffID = staffID,
                        ITID = itID
                    };
                database.Tickets.Add(ticket);


                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 3, 1),
                        EndDate = new DateTime(2019, 3, 7),
                        Note = "Screen freezes ever so often",
                        IssueType = "Hardware",
                        StaffID = staffID,
                        ITID = itID
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2018, 12, 4),
                        EndDate = new DateTime(2019, 1, 4),
                        Note = "Water Damage. Spilled Coffee on it.",
                        IssueType = "Hardware",
                        StaffID = staffID,
                        ITID = itID
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 3, 1),
                        EndDate = new DateTime(2019, 3, 9),
                        Note = "Cannot connect to Wi-Fi",
                        IssueType = "Hardware",
                        StaffID = staffID,
                        ITID = null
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
                        EstimatedTime = new TimeSpan(00, 20, 00),
                        TicketID = 1
                    };
                database.Details.Add(detail);
                Ticket ticket = database.Tickets.Find(1);
                ticket.DetailList.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "Finished",
                        Complexity = "Easy",
                        EstimatedTime = new TimeSpan(00, 20, 00),
                        TicketID = 2
                    };
                database.Details.Add(detail);
                ticket = database.Tickets.Find(2);
                ticket.DetailList.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "In Progress",
                        Complexity = "Difficult",
                        EstimatedTime = new TimeSpan(00, 30, 00),
                        TicketID = 3
                    };
                database.Details.Add(detail);
                ticket = database.Tickets.Find(2);
                ticket.DetailList.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "In Progress",
                        Complexity = "Intermediate",
                        EstimatedTime = new TimeSpan(00, 30, 00),
                        TicketID = 4
                    };
                database.Details.Add(detail);
                ticket = database.Tickets.Find(4);
                ticket.DetailList.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "Ordering Part",
                        Complexity = "Easy",
                        EstimatedTime = new TimeSpan(02, 00, 00),
                        TicketID = 5
                    };
                database.Details.Add(detail);
                ticket = database.Tickets.Find(4);
                ticket.DetailList.Add(detail);

                detail
                    = new Detail
                    {
                        Status = "In Progress",
                        Complexity = "Easy",
                        EstimatedTime = new TimeSpan(02, 00, 00),
                        TicketID = 6
                    };
                database.Details.Add(detail);
                ticket = database.Tickets.Find(6);
                ticket.DetailList.Add(detail);

                database.SaveChanges();
            }

        }
    }
}