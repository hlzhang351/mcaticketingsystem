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
using MVCWebAppSP2019Group6.Models.TicketModel;
using MVCWebAppSP2019Group6.ViewModels;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class TicketController : Controller
    {
        //private ApplicationDbContext database;


        //public TicketController(ApplicationDbContext dbContext)
        //{
        //    database = dbContext;
        //}

        private ITicketRepo ticketRepoInterface;

        public TicketController(ITicketRepo ticketRepoInterface)
        {
            this.ticketRepoInterface = ticketRepoInterface;


        }



        //private void PopulateDropDownLists()
        //{
        //    ViewData["TicketList"] =
        //        new SelectList(database.Tickets,"TicketID");
        //}

        //[HttpGet]

        //public IActionResult CreateTicket()
        //{
        //    ViewData["Ticket"] =
        //        new SelectList(database.Tickets);
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult CreateTicket([Bind("IssueType", "TicketID", "Note", "Email")]Ticket ticket)
        //{
        //    database.Tickets.Add(ticket);
        //    database.SaveChanges();

        //    return RedirectToAction("SearchTickets");
        //}
        
        public IActionResult ListTicketDetails()
        {
            List<Ticket> ticketList
                = ticketRepoInterface.ListTicketDetails();

            return View(ticketList);
        }

        //[HttpGet]
        //public IActionResult DeleteTicket(int? TicketID, Ticket ticket)
        //{
        //    ticket = database.Tickets.Find(TicketID);

        //    database.Tickets.Remove(ticket);
        //    database.SaveChanges();

        //    return RedirectToAction("ListTicketDetails");
        //}

        [HttpGet]
        public IActionResult SearchTickets()
        {

            SearchTicketViewModel model = new SearchTicketViewModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult SearchTickets(int? ticketID)
        {
            List<Ticket> ticketList = ticketRepoInterface.SearchTickets(ticketID);

            return View(ticketList);
        }
        public IActionResult SearchTickets
     (int ticketID)
        {
            List<Ticket> ticketList =
                ticketRepoInterface.SearchTickets(ticketID);

            return View(ticketList);

            /*IQueryable<Ticket> ticketList =
                database.Tickets.Include(d => d.DetailList);

            if (model.TicketID != null)
            {

                ticketList = ticketList.Where(t => t.TicketID == model.TicketID);
            }

            if(model.IssueType != "null")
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

                ticketList = newticketlist;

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

            return View(model);*/
        }

        [HttpGet]
        public IActionResult AddTicket()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AddTicket(Ticket ticket)
        {
            await ticketRepoInterface.AddTicket(ticket); //await = async method

            return RedirectToAction("ListTicketDetails");
        }

        [HttpGet]
        public IActionResult EditTicket()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> EditTicket(Ticket ticket)
        {
            await ticketRepoInterface.EditTicket(ticket); 
            return RedirectToAction("ListTicketDetails");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTicket(int? ticketID)
        {
           //Will add more UI logic
           await DeleteTicketHelper(ticketID);

            return RedirectToAction("SearchTicketDetails");
        }

        public async Task DeleteTicketHelper(int? ticketID)
        {
            await ticketRepoInterface.DeleteTicket(ticketID);
        }

        //   [HttpGet]
        //   public IActionResult EditTicketDetails(int? ticketID, Detail detail)
        //   {
        //       detail =
        //           database.Details.Find(ticketID);

        //       return View(detail);
        //   }

        //   [HttpPost]
        //   public IActionResult EditTicketDetails(Detail detail)
        //   {
        //       database.Details.Update(detail);
        //       database.SaveChanges();

        //       return RedirectToAction("ListTicketDetails");
        //   }

    }
} 