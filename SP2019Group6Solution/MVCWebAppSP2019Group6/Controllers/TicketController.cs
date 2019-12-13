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
    public class TicketController : Controller
    {

        private ApplicationDbContext database;

        public TicketController(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }

        private void PopulateDropDownLists()
        {
            ViewData["TicketList"] =
                new SelectList(database.Tickets, "TicketID");
        }

        [HttpGet]

        public IActionResult AddTicket()
        {
            ViewData["Ticket"] =
                new SelectList(database.Tickets);
            return View();
        }
        [HttpPost]
        public IActionResult AddTicket([Bind("IssueType", "TicketID", "Note", "Email")]Ticket ticket)
        {
            string userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;

            ticket.StaffID = userID;
            database.Tickets.Add(ticket);
            database.SaveChanges();

            if (User.IsInRole("IT"))
            {
                return RedirectToAction("MyTickets");
            }
            if (User.IsInRole("Staff"))
            {
                return RedirectToAction("MyTickets");
            }

            return View("AddTicket");
        }

        public IActionResult ListTicketDetails()
        {
            List<Ticket> ticketList = database.Tickets
                .Include(d => d.DetailList).ToList<Ticket>();

            return View(ticketList);
        }

        [HttpGet]
        public IActionResult DeleteTicket(int? ticketID, Ticket ticket)
        {
            string userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;

            List<Ticket> ticketList = database.Tickets
                .Include(t => t.DetailList)
                .ToList<Ticket>();

            ticket = database.Tickets.Find(ticketID);
            ticket.ITID = userID;
            database.Remove(ticket);
            database.SaveChanges();
            if(User.IsInRole("IT"))
            {
                return RedirectToAction("MyTickets");
            }
            if(User.IsInRole("Staff"))
            {
                return RedirectToAction("MyTickets");
            }
            else
            {
                return View("SearchTickets");
            }
        }

        [HttpGet]
        public IActionResult SearchTickets()
        {

            SearchTicketViewModel model = new SearchTicketViewModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult SearchTickets
            (SearchTicketViewModel model)
        {
            ViewData["DetailList"] = new SelectList(database.Details, "DetailID", "Status");
            ViewData["StaffList"] = new SelectList(database.Staffs, "StaffID", "FullName");

            IQueryable<Ticket> ticketList = database.Tickets
                .Include(t => t.Staff)
                .Include(t => t.DetailList);

            if (model.StaffID == null)
            {
                if (model.StaffID != null)
                {
                    ticketList = ticketList
                        .Where(t => t.Staff.StaffID
                        == model.StaffID);
                }
            }

            if (model.TicketID != null)
            {

                ticketList = ticketList.Where(t => t.TicketID == model.TicketID);
            }

            if (model.IssueType != "null")
            {
                ticketList = ticketList.Where(i => i.IssueType == model.IssueType);
            }

            if (model.StartSearchDate != null)
            {
                ticketList = ticketList
                    .Where(d => d.StartDate.Date 
                    >= model.StartSearchDate.Value.Date);

                
            }

            if (model.EndSearchDate != null)
            {
                ticketList = ticketList
                    .Where(d => d.EndDate.Date 
                    >= model.EndSearchDate.Value.Date);
            }

            if (model.Status != null)
            {
                List<Ticket> newticketlist = null;

                foreach (Ticket eachTicket in ticketList)
                {
                    foreach (Detail eachDetail in eachTicket.DetailList)
                        if (eachDetail.Status == model.Status)
                        {
                            newticketlist.Add(eachTicket);
                        }
                }

                //ticketList = newticketlist;

            }

            if (model.Complexity != null)
            {
                List<Ticket> newticketlist = null;

                foreach (Ticket eachTicket in ticketList)
                {
                    foreach (Detail eachDetail in eachTicket.DetailList)
                        if (eachDetail.Complexity == model.Complexity)
                        {
                            newticketlist.Add(eachTicket);
                        }
                }

            }
            model.TicketList = ticketList.ToList<Ticket>();

            return View(model);
        }

        [HttpGet]
        public IActionResult EditTicket(int? ticketID)
        {
            ViewData["DetailList"] = new SelectList(database.Details, "DetailID", "Status");
            ViewData["StaffList"] = new SelectList(database.Staffs, "StaffID", "FullName");

            Ticket ticket = database.Tickets.Find(ticketID);

            PopulateDropDownLists();
            return View(ticket);
        }

        [HttpPost]
        public IActionResult EditTicket(Ticket ticket, Detail detail)
        {
            database.Tickets.Update(ticket);
            database.SaveChanges();

            return RedirectToAction("SearchTickets");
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
    }
}