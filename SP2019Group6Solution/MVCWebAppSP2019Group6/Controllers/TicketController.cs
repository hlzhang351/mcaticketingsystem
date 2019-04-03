using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MVCWebAppSP2019Group6.Data;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class TicketController : Controller
    {
        private ApplicationDbContext database;

        public TicketController(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }
        //public IActionResult ListAllStaffTickets()
        //{
        //    List<Ticket> ticketList
        //        = database.Ticket.Include(c => c.Staff).ToList<Ticket>();

        //    return View(ticketList);
        //}
        public IActionResult Index()
        {
            return View();
        }
    }
}