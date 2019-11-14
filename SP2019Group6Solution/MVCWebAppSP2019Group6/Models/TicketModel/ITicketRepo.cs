using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models.TicketModel
{
    public interface ITicketRepo
    {
        IQueryable<Ticket> TicketList { get; }
        List<Ticket> ListTicketDetails();

        List<Ticket> SearchTickets(int? ticketID);

        Task AddTicket(Ticket ticket);

        Task EditTicket(Ticket ticket);

        Task DeleteTicket(int? ticketID);
    }
}
