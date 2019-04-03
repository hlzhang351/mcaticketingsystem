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
            if (!database.Staff.Any())
            {
                Staff staff = new Staff
                {
                    Firstname = "John",
                    Lastname = "Doe",
                    StaffRole = "Manager",
                    Email = "johndoe@email.com"
                };
                database.Staff.Add(staff);

                staff = new Staff
                {
                    Firstname = "Jane",
                    Lastname = "Doe",
                    StaffRole = "IT Tech",
                    Email = "janedoe@email.com"
                };
                database.Staff.Add(staff);

                database.SaveChanges();

            }

            if (!database.IssuedBy.Any())
            {
                IssuedBy issuedBy = new IssuedBy
                {
                    StaffID = 1,
                    TicketID = 1

                };
                database.IssuedBy.Add(issuedBy);
                database.SaveChanges();
            }

            //if(!database.Ticket.Any())
            //{
            //	Ticket ticket = new Ticket
            //	{
            //		Log = "Resolved",
            //		StaffID = 1
            //	};
            //    database.Ticket.Add(ticket);

            //    ticket = new Ticket
            //    {
            //        TicketNotes = "Unresolved",
            //StaffID = 2
            //};
            //database.Tickets.Add(ticket);

            //database.SaveChanges();

        }
    }
}
