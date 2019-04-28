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
            ViewData["TicketDetails"] =
                new SelectList(database.Tickets,database.Details);
        }

        [HttpGet]

        public IActionResult CreateTicket()
        {
            ViewData["Ticket"] =
                new SelectList(database.Tickets);
            return View();
        }
        [HttpPost]
        public IActionResult CreateTicket([Bind("IssueType", "TicketID", "Note", "Email")]Ticket ticket)
        {
            database.Tickets.Add(ticket);
            database.SaveChanges();

            return RedirectToAction("SearchTickets");
        }
        
        public IActionResult ListTicketDetails()
        {
            List<Ticket> ticketList = database.Tickets
                .Include(d => d.DetailList).ToList<Ticket>();

            return View(ticketList);
        }

        [HttpGet]
        public IActionResult DeleteTicket(int ticketID)
        {
            Ticket ticket = database.Tickets.Find(ticketID);

            //database.Tickets.Remove(ticket);
            //database.SaveChanges();

            return View(ticket);
        }
        [HttpPost]
        public IActionResult DeleteTicket(int? ticketID, string useless)
        {
            Ticket ticket = database.Tickets.Find(ticketID);
            if (ticket == null)
            {
                return View(ticket);
            }
            database.Tickets.Remove(ticket);
            database.SaveChanges();

            return RedirectToAction("ListTicketDetails");
        }
        [HttpGet]
        public IActionResult SearchTickets()
        {
            ViewData["DetailList"] = new SelectList(database.Details, "S");

            SearchTicketViewModel model = new SearchTicketViewModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult SearchTickets
     (SearchTicketViewModel model)
        {


            IQueryable<Ticket> ticketList =
                database.Tickets.Include(d => d.DetailList);

            if (model.TicketID != 0)
            {

                ticketList = ticketList.Where(t => t.TicketID == model.TicketID);
            }

            if(model.IssueType != null)
            {
                ticketList = ticketList.Where(i => i.IssueType == model.IssueType);
            }

                 
            if (model.StartSearchDate != null)
            {
                ticketList = ticketList.Where(d => d.StartDate.Date >= model.StartSearchDate.Value.Date);
            }

            if (model.EndSearchDate != null)
            {
                ticketList = ticketList.Where(d => d.EndDate.Date >= model.EndSearchDate.Value.Date);
            }

            //if (model.Status != null)
            //{
            //    List<Ticket> newticketlist = null;

            //    foreach (Ticket eachTicket in ticketList)
            //    {
            //        foreach (Detail eachDetail in eachTicket.DetailList)
            //            if (eachDetail.Status == model.Status)
            //            {
            //                newticketlist.Add(eachTicket);
            //            }
            //    }

            //    ticketList = newticketlist;

            //}

            //if (model.Complexity != null)
            //{
            //    List<Ticket> newticketlist = null;

            //    foreach (Ticket eachTicket in ticketList)
            //    {
            //        foreach (Detail eachDetail in eachTicket.DetailList)
            //            if (eachDetail.Complexity == model.Complexity)
            //            {
            //                newticketlist.Add(eachTicket);
            //            }
            //    }

            //}
            model.TicketList = ticketList.ToList<Ticket>();

            return View(model);
        }
        [HttpGet]
        public IActionResult EditTicketDetails(int? ticketID)
        {
            Ticket ticket =
                database.Tickets.Find(ticketID);

            PopulateDropDownLists();
            return View(ticket);
        }

        [HttpPost]
        public IActionResult EditTicketDetail([Bind("IssueType", "TicketID", "Note", "EndDate", "Status", "Complexity", "EstimatedTime", "ActualTime")]Ticket ticket)
        {
            database.Tickets.Update(ticket);
            database.SaveChanges();

            return RedirectToAction("ListTicketDetails");
        } 
    }
} 