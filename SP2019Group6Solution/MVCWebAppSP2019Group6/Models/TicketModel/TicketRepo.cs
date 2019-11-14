using Microsoft.EntityFrameworkCore;
using MVCWebAppSP2019Group6.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models.TicketModel
{
    public class TicketRepo : ITicketRepo
    {

        private ApplicationDbContext database;

        public TicketRepo(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }

        //public TicketRepo(ITicketRepo ticketRepoInterface)
        //{
        //    this.ticketRepoInterface = ticketRepoInterface;


        //}
        public Task AddTicket(Ticket ticket)
        {
            database.Tickets.AddAsync(ticket);
            return database.SaveChangesAsync();
        }
        public IQueryable<Ticket> TicketList
        {
            get
            {
                IQueryable<Ticket> ticketList =
                    database.Tickets
                    .Include(t => t.Staff);

                ticketList =
                    database.Tickets
                    .Include(t => t.IT);

                return ticketList;
            }
        }

        public Task EditTicket(Ticket ticket)
        {
            database.Tickets.Update(ticket);
            return database.SaveChangesAsync();
        }

        public Task DeleteTicket(int? ticketID)
        {
            Ticket ticket = database.Tickets.Find(ticketID);//will complain if use FindAsync
            database.Tickets.Remove(ticket);
            return database.SaveChangesAsync();
        }

        public List<Ticket> ListTicketDetails()
        {
            List<Ticket> ticketList 
                = database.Tickets
                .Include(d => d.DetailList)
                .ToList<Ticket>();

            return ticketList;
        }

        public List<Ticket> SearchTickets(int? ticketID)
        {
            List<Ticket> ticketList
                = database.Tickets
                .Where(t => t.TicketID == ticketID)
                .Include(d => d.DetailList)
                .ToList<Ticket>();

            return ticketList;
        }
    }
}
