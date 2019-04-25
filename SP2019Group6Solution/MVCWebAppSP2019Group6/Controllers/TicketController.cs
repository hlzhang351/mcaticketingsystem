using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCWebAppSP2019Group6.Data;
using MVCWebAppSP2019Group6.Models;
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
            ViewData["Tickets"] =
                new SelectList(database.Tickets, "TicketID");
        }

        [HttpGet]

        public IActionResult CreateTicket()
        {
            ViewData["Issues"] =
                new SelectList(database.Issues, "IssueID", "IssueType");
            return View();
        }
        [HttpPost]
        public IActionResult CreateTicket([Bind("IssueID", "TicketID", "Note", "StaffID")]Ticket ticket)
        {
            database.Tickets.Add(ticket);
            database.SaveChanges();

            return RedirectToAction("SearchTickets");
        }
        
        public IActionResult ListTicketDetails()
        {
            List<Ticket> ticketList = database.Tickets
                .Include(d => d.Detail).ToList<Ticket>();

            return View(ticketList);
        }

        [HttpGet]
        public IActionResult DeleteTicket(int ticketID)
        {
            Ticket ticket = database.Tickets.Find(ticketID);

            database.Tickets.Remove(ticket);
            database.SaveChanges();

            return RedirectToAction("SearchTickets");
        }

        [HttpGet]
        public IActionResult SearchTickets()
        {
            ViewData["TicketList"] = new SelectList(database.Tickets, "TicketID");

            SearchTicketViewModel model = new SearchTicketViewModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult SearchTickets
     (SearchTicketViewModel model)
        {
            ViewData["TicketList"] = new SelectList(database.Tickets, "TicketID");
            IQueryable<Ticket> ticketList =
                database.Tickets.Include(d => d.Detail);
            IQueryable<Detail> detailList =
                database.Details;

            if (model.TicketID != null)
            {

                ticketList = ticketList.Where(t => t.TicketID == model.TicketID);
            }

            if(model.IssueID != null)
            {
                ticketList = ticketList.Where(i => i.IssueID == model.IssueID);
            }

            if (model.StaffID != null)
            {
                ticketList = ticketList.Where(s => s.Staff.StaffID == model.StaffID);
            }
                 
            if (model.StartSearchDate.Value != null)
            {
                ticketList = ticketList.Where(d => d.StartDate.Date >= model.StartSearchDate.Value.Date);
            }

            if (model.EndSearchDate.Value != null)
            {
                ticketList = ticketList.Where(d => d.EndDate.Date >= model.EndSearchDate.Value.Date);
            }

            if(model.Status != null)
            {
                detailList = detailList.Where(s => s.Status == model.Status);
            }

            /*if (model.Complexity != null)
            {
                detailList = detailList.Where(d = d.Complexity == model.Complexity);
            }*/

            model.TicketList = ticketList.ToList<Ticket>();

            return View(model);
        }
        [HttpGet]
        public IActionResult EditTicketDetails(int ticketID)
        {
            Ticket ticket =
                database.Tickets.Find(ticketID);

            PopulateDropDownLists();
            return View(ticket);
        }

        [HttpPost]
        public IActionResult EditTicketDetail([Bind("IssueID", "TicketID", "Note", "EndDate", "Status", "Complexity", "EstimatedTime", "ActualTime")]Ticket ticket)
        {
            database.Tickets.Update(ticket);
            database.SaveChanges();

            return RedirectToAction("SearchTickets");
        } 
    }
} 