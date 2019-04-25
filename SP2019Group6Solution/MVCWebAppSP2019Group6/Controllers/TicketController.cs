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
                new SelectList(database.Tickets);
            return View();
        }
        [HttpPost]
        public IActionResult CreateTicket([Bind("IssueType", "TicketID", "Note", "StaffID")]Ticket ticket)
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

            List<Ticket> ticketList =
                database.Tickets.Include(d => d.DetailList).ToList();

            if (model.TicketID != 0)
            {

                ticketList = ticketList.Where(t => t.TicketID == model.TicketID).ToList();
            }

            if(model.IssueType != null)
            {
                ticketList = ticketList.Where(i => i.IssueType == model.IssueType).ToList();
            }

                 
            //if (model.StartSearchDate.Value != null)
            //{
                //ticketList = ticketList.Where(d => d.StartDate.Date >= model.StartSearchDate.Value.Date).ToList();
            //}

            //if (model.EndSearchDate.Value != null)
            //{
            //    ticketList = ticketList.Where(d => d.EndDate.Value.Date >= model.EndSearchDate.Value.Date).ToList();
            //}

            //if(model.Status != null)
            //{
            //    List<Ticket> newticketlist = null;

            //    foreach (Ticket eachTicket in ticketList)
            //    {
            //        foreach(Detail eachDetail in eachTicket.DetailList)
            //            if(eachDetail.Status == model.Status)
            //            {
            //                newticketlist.Add(eachTicket);
            //            }
            //    }
                //foreach (Ticket eachTicket in ticketList)
                //{
                //    foreach (Detail eachDetail in eachTicket.DetailList)
                //        if (eachDetail.Complexity == model.Complexity)
                //        {
                //            newticketlist.Add(eachTicket);
                //        }
                //}

                //ticketList = newticketlist;

            //}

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