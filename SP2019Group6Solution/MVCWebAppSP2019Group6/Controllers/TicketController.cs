using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        public IActionResult CreateTicket([Bind("IssueID", "TicketID", "Note")]Ticket ticket)
        {
            database.Tickets.Add(ticket);
            database.SaveChanges();

            return RedirectToAction("SearchTicket");
        }
        public IActionResult ListTicketDetails()
        {
            IQueryable<Ticket> ticketList = database.Tickets
                .Include(d => d.Detail);

            return View(ticketList);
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

            /*if(model.Status != null)
            {
                ticketList = ticketList.Where(t => t.Status >= model.Status);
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
        /*public IActionResult ListTicketIssues()
        {
            List<Ticket> ticketList = database.Tickets.Include(i => i.Issue).ToList<Ticket>();

            return View(ticketList);
        }*/

        //      [HttpGet]
        //public IActionResult SearchTicket()
        //      {
        //          ViewData["TicketList"] = new SelectList(database.Tickets, "TicketID");

        //          SearchIssueViewModel model = new SearchIssueViewModel();
        //          return View(model);
        //      }

        //      [HttpPost]
        //      public IActionResult SearchTicket(SearchIssueViewModel model)
        //      {


        //          ViewData["TicketList"] = new SelectList(database.Tickets, "TicketID");

        //          IQueryable<Ticket> ticketList = database.Tickets
        //              .Include(t => t.Staff);

        //          if (model.TicketID != null)
        //          {
        //              ticketList = ticketList
        //                  .Where(t => t.Staff.StaffID
        //                  == model.TicketID);
        //          }

        //          if (model.StartSearchDate != null)
        //          {
        //              ticketList = ticketList
        //                  .Where(d => d.StartDate.Date
        //                  >= model.StartSearchDate.Value.Date);
        //          }
        //          if (model.EndSearchDate != null)
        //          {
        //              ticketList = ticketList
        //                  .Where(d => d.EndDate.Date
        //                  >= model.EndSearchDate.Value.Date);
        //          }

        //          model.IssueList
        //              = IssueList.ToList<Issue>();

        //          return View(model);
        //}

        //[HttpGet]
        //public IActionResult SearchTickets()
        //{
        //          ViewData["TicketList"] = new SelectList(database.Tickets, "TicketID", "StartDate");

        //          //SearchIssueViewModel model = new SearchIssueViewModel();
        //          SearchIssueViewModel model = new SearchIssueViewModel();
        //          return View(model);
        //}

        //      [HttpPost]
        //      public IActionResult SearchTickets(SearchIssueViewModel model)
        //      {


        //          ViewData["TicketList"] = new SelectList(database.Tickets, "TicketID");

        //          IQueryable<Ticket> ticketList = database.Tickets
        //              .Include(t => t.Staff);

        //          if (model.TicketID != null)
        //          {
        //              ticketList = ticketList
        //                  .Where(t => t.Staff.StaffID
        //                  == model.TicketID);
        //          }

        //          if (model.StartSearchDate != null)
        //          {
        //              ticketList = ticketList
        //                  .Where(d => d.StartDate.Date
        //                  >= model.StartSearchDate.Value.Date);
        //          }
        //          if (model.EndSearchDate != null)
        //          {
        //              ticketList = ticketList
        //                  .Where(d => d.EndDate.Date
        //                  >= model.EndSearchDate.Value.Date);
        //          }

        //          model.issueList
        //              = IssueList.ToList<Issue>();

        //          return View(model);
        //      }



        //public IActionResult ListAllTickets()
        //{
        //	List<Ticket> ticketList
        //			= database.Tickets
        //			.Include(t => t.Staff)
        //			.ToList<Ticket>();

        //	return View(ticketList);

        //}
        //private void PopulateDropDownLists()
        //{
        //	ViewData["Tickets"] =
        //		new SelectList(database.Tickets, "TicketID");
        //}

        //[HttpGet]
        //public IActionResult AddTicket()
        //{
        //	PopulateDropDownLists();
        //	return View();
        //}
        //[HttpPost]
        //public IActionResult AddTicket(Ticket Ticket)
        //{
        //	database.Tickets.Add(Ticket);
        //	database.SaveChanges();

        //	return RedirectToAction("SearchTicket");
        //}




        //[HttpGet]
        //      public IActionResult SearchTicketIssue()
        //      {
        //          ViewData["IssueList"]
        //              = new SelectList(database.Issues, "IssueID");

        //          SearchIssueViewModel
        //          model = new SearchIssueViewModel();


        //          return View();


        //      }

        //      [HttpPost]

        //      public IActionResult SearchIssue(SearchIssueViewModel model)
        //      {

        //          ViewData["IssueList"]
        //              = new SelectList(database.Issues, "IssueID");

        //          IQueryable<Issue> IssueList =
        //              database.Issues.Include(t => t.TicketID);

        //          if (model.TicketID != null)
        //          {
        //              IssueList = IssueList
        //              .Where(
        //              == model.Status);
        //          }

        //          model.IssueList = IssueList.ToList<Issue>();

        //          return View();

        //      }

        //public IActionResult Index()
        //      {
        //          return View();
        //      }
    //}
}