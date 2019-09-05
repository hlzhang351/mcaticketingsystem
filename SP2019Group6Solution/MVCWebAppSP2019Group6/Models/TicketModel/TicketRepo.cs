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
                .Include(d => d.DetailList)
                .ToList<Ticket>();

            return ticketList;
        }
    }
}
