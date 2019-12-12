using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCWebAppSP2019Group6.Data;
using MVCWebAppSP2019Group6.Models;
using MVCWebAppSP2019Group6.Models.DetailModel;
using MVCWebAppSP2019Group6.Models.TicketModel;
using MVCWebAppSP2019Group6.ViewModels;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class SessionController : Controller
    {
        private ApplicationDbContext database;
        private IDetailRepo detailRepoInterface;
        private ITicketRepo ticketRepoInterface;

        public SessionController(ApplicationDbContext dbContext, IDetailRepo detailRepoInterface, ITicketRepo ticketRepoInterface)
        {
            this.database = dbContext;
            this.detailRepoInterface = detailRepoInterface;
            this.ticketRepoInterface = ticketRepoInterface;
        }
        public void PopulateDropDownList()
        {
            ViewData["DetailList"] =
                new SelectList(detailRepoInterface.ListAllDetails(),
                "DetailID");
            ViewData["TicketList"] =
                new SelectList(ticketRepoInterface.ListTicketDetails(),
                "TicketID");
        }

        [Authorize(Roles = "IT")]
        public IActionResult ListAvailableTickets(string itID)
        {
            string ITID = HttpContext.Session.GetString("ITID");

            //HttpContext.Session.SetString("ITID", itID); //uppercase to indicate that you're holding it in that particular container

            string userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;

            //ViewData["FullName"] = database.ITs.Find(itID).FullName;

            List<Ticket> ticketList =
                database.Tickets
                .Include(t => t.DetailList)
                .Where(t => t.ITID == itID)
                .ToList<Ticket>();


            return View(ticketList);
        }

        [Authorize(Roles = "IT")]
        public IActionResult ListClaimedTickets(int ticketID)
        {
            string itID = HttpContext.Session.GetString("ITID");

            //HttpContext.Session.SetString("ITID", itID); //uppercase to indicate that you're holding it in that particular container

            string userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;

            //ViewData["FullName"] = database.ITs.Find(itID).FullName;

            List<Ticket> ticketList =
                database.Tickets
                .Include(t => t.DetailList)
                .Where(t => t.ITID == itID)
                .ToList<Ticket>();

            Ticket ticket = database.Tickets.Find(ticketID);
            ticket.ITID = userID;
            database.Update(ticket);
            database.SaveChanges();

            return RedirectToAction("MyTickets");
        }

        public IActionResult MyTickets(int ticketID)
        {
            string userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            string itID = HttpContext.Session.GetString("ITID");
            string staffID = HttpContext.Session.GetString("StaffID");

            List<Ticket> ticketList =
                database.Tickets
                .Include(t => t.DetailList)
                .Where(t => t.ITID == userID || t.StaffID == userID)
                .ToList<Ticket>();


            return View(ticketList);
        }

        [Authorize(Roles = "IT")]
        public IActionResult ClaimedTickets(int ticketID)
        {
            string userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;

            List<Ticket> ticketList = database.Tickets
                .Include(t => t.DetailList)
                .ToList<Ticket>();

            Ticket ticket = database.Tickets.Find(ticketID);
            ticket.ITID = userID;
            database.Update(ticket);
            database.SaveChanges();

            return View(ticketList);
        }

        [HttpGet]
        public IActionResult AddNewDetail(int? ticketID)
        {
            ViewData["TicketList"] = new SelectList(database.Tickets, "TicketID", "IssueType");
            ViewData["DetailList"] = new SelectList(database.Details, "DetailID", "Status");

            Ticket ticket = database.Tickets.Find(ticketID);

            PopulateDropDownList();
            return View();
        }

        [HttpPost]
        public IActionResult AddNewDetail(SearchTicketViewModel searchTicketViewModel, int? ticketID)
        {
            if (ModelState.IsValid)
            {
                Detail detail = new Detail();

                detail.Status = searchTicketViewModel.Status;
                detail.Complexity = searchTicketViewModel.Complexity;
                detail.EstimatedTime = searchTicketViewModel.EstimatedTime;

                database.Details.Add(detail);
                database.SaveChanges();

                Ticket ticket = database.Tickets.Find(ticketID);
                ticket.addDetail(detail);

                database.Tickets.Update(ticket);
                database.SaveChanges();

                return RedirectToAction("MyTickets");
            }
            else
            {
                return View(searchTicketViewModel);

            }
        }
    }
}