using MVCWebAppSP2019Group6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Data
{
    public class DbInitializer
    {
        public static void Initialize(ApplicationDbContext database)
        {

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

            if (!database.Tickets.Any())
            {
                Ticket ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 1, 1),
                        EndDate = new DateTime(2019, 1, 2),
                        Note = "Ticket was resolved with ease",
                        StaffID = 1
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 2, 17),
                        EndDate = new DateTime(2019, 2, 20),
                        Note = "Ticket involved the new application - uninstalled the application",
                        StaffID = 2
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 1, 18),
                        EndDate = new DateTime(2019, 2, 2),
                        Note = "Issue was difficult to resolve",
                        StaffID = 3
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 3, 1),
                        EndDate = new DateTime(2019, 3, 7),
                        Note = "Database Issue - now fixed",
                        StaffID = 4
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2018, 12, 4),
                        EndDate = new DateTime(2019, 1, 4),
                        Note = "Hardware Issue - New Disk Reader",
                        StaffID = 2
                    };
                database.Tickets.Add(ticket);

                ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 3, 1),
                        EndDate = new DateTime(2019, 3, 9),
                        Note = "Networking Issue - now fixed",
                        StaffID = 4
                    };
                database.Tickets.Add(ticket);

                database.SaveChanges();



            }

            //if (!database.IssuedBys.Any())
            //{

            //    IssuedBy issuedBy = new IssuedBy
            //    {
            //        StaffID = 3,
            //        TicketID = 3,

            //    };

            //    database.IssuedBys.Add(issuedBy);

            //    issuedBy = new IssuedBy
            //    {
            //        StaffID = 4,
            //        TicketID = 2,


            //    };
            //    database.IssuedBys.Add(issuedBy);
            //    issuedBy = new IssuedBy
            //    {
            //        StaffID = 1,
            //        TicketID = 1,


            //    };
            //    database.IssuedBys.Add(issuedBy);
            //    issuedBy = new IssuedBy
            //    {
            //        StaffID = 2,
            //        TicketID = 2,


            //    };
            //    database.IssuedBys.Add(issuedBy);
            //    issuedBy = new IssuedBy
            //    {
            //        StaffID = 1,
            //        TicketID = 5,


            //    };
            //    database.IssuedBys.Add(issuedBy);
            //    issuedBy = new IssuedBy
            //    {
            //        StaffID = 3,
            //        TicketID = 4,


            //    };
                //    database.IssuedBys.Add(issuedBy);
                //    database.SaveChanges();
                //everyone does initializer for their assigned class
                //Nick -- Ticket
                //Rachel -- Staff
                //Helen -- Issue
                //Grace -- IssuedBy

            }

        }
    }
}