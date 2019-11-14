using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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
        //private ApplicationDbContext database;


        //public TicketController(ApplicationDbContext dbContext)
        //{
        //    database = dbContext;
        //}

        private ITicketRepo ticketRepoInterface;
        private IDetailRepo detailRepoInterface;

        public TicketController(ITicketRepo ticketRepoInterface,
            IDetailRepo detailRepo)
        {
            this.ticketRepoInterface = ticketRepoInterface;
            this.detailRepoInterface = detailRepo;
        }

        public void PopulateDropDownList()
        {
            ViewData["TicketList"]
                = new SelectList(ticketRepoInterface.ListTicketDetails(),
                "TicketID", "IssueType");

            ViewData["DetailList"]
                = new SelectList(detailRepoInterface.ListAllDetails(),
                "DetailID", "Status");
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
            PopulateDropDownList();

            SearchTicketViewModel model = new SearchTicketViewModel();

            return View(model);
        }
        //public int ValidateUser(out string userID)//output parameter
        //{
        //    userID = null;
        //    int ticketID = 0;

        //    if (User.Identity.IsAuthenticated)
        //    {
        //        userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;
        //        if (User.IsInRole("Staff"))
        //        {
        //            ticketID = ticketRepoInterface.FindTicketOfStaff(userID);
        //        }
        //    }//end outer if
        //    return ticketID;
        //}//end of ValidateUser

        public SearchTicketViewModel SearchTicketsHelper
            (SearchTicketViewModel model, string staffID)
        {
            IQueryable<Ticket> ticketList =
                ticketRepoInterface.TicketList;

            IQueryable<Detail> detailList =
                detailRepoInterface.DetailList;

            if (model.TicketID != 0)
            {
                ticketList = ticketList
                    .Where(t => t.TicketID
                    == model.TicketID);

            }

            //if (ticketID == 0)
            //{
            //    if (model.TicketID != null)
            //    {
            //        ticketList = ticketList
            //            .Where(t => t.TicketID
            //            == ticketID);
            //    }

            //}

            if (model.IssueType == null)
            {
                if (model.IssueType != null)
                {
                    ticketList = ticketList
                        .Where(t => t.IssueType
                        == model.IssueType);
                }
            }

            if (model.StartSearchDate != null)
            {
                ticketList = ticketList
                    .Where(t => t.StartDate
                    == model.StartSearchDate);
            }

            if (model.EndSearchDate != null)
            {
                ticketList = ticketList
                    .Where(t => t.EndDate
                    == model.EndSearchDate);
            }

            if (model.Status != null)
            {
                detailList = detailList
                    .Where(d => d.Status
                    == model.Status);
            }

            if (model.Complexity != null)
            {
                detailList = detailList
                    .Where(d => d.Complexity
                    == model.Complexity);
            }

            if (ticketList.Count() != 0)
            {
                model.TicketList
                    = ticketList.ToList<Ticket>();

            }
            else
            {
                model.TicketList = null;
            }

            return model;
        }



        [HttpPost]
        public IActionResult SearchTickets(SearchTicketViewModel model)
        {
            PopulateDropDownList();

            //Find if the User is a Farmer

            string userID = null;
            string staffID = null;
            SearchTicketViewModel resultModel = new SearchTicketViewModel();

            if (userID != null)
            {
                resultModel
                    = SearchTicketsHelper(model, staffID);

                //Now do the grouping
                resultModel.GroupingByStaffAndTicket
                    = Grouping(resultModel.TicketList);
            }
            else
            {
                resultModel.TicketList = null;
                resultModel.GroupingByStaffAndTicket = null;
            }

            return View(resultModel);
        }

        public List<GroupingViewModel> Grouping(List<Ticket> ticketList)
        {
            List<GroupingViewModel> groupingList
                = new List<GroupingViewModel>();

            groupingList
                = ticketList
                .GroupBy(t => new { t.TicketID, t.StaffID })
                .Select(gvm => new GroupingViewModel
                {
                    IssueType = gvm.First().IssueType,
                    FirstName = gvm.First().Staff.FirstName
                }
                )
                .ToList<GroupingViewModel>();

            return groupingList;
        }

        //public IActionResult SearchTickets
        //    (int ticketID)
        //{
        //    List<Ticket> ticketList =
        //        ticketRepoInterface.SearchTickets(ticketID);

        //    return View(ticketList);

        //    /*IQueryable<Ticket> ticketList =
        //        database.Tickets.Include(d => d.DetailList);

        //    if (model.TicketID != null)
        //    {

        //        ticketList = ticketList.Where(t => t.TicketID == model.TicketID);
        //    }

        //    if(model.IssueType != "null")
        //    {
        //        ticketList = ticketList.Where(i => i.IssueType == model.IssueType);
        //    }


        //    if (model.StartSearchDate != null)
        //    {
        //        ticketList = ticketList.Where(d => d.StartDate.Date >= model.StartSearchDate.Value.Date);
        //    }

        //    if (model.EndSearchDate != null)
        //    {
        //        ticketList = ticketList.Where(d => d.EndDate.Date >= model.EndSearchDate.Value.Date);
        //    }

        //    if (model.Status != null)
        //    {
        //        List<Ticket> newticketlist = null;

        //        foreach (Ticket eachTicket in ticketList)
        //        {
        //            foreach (Detail eachDetail in eachTicket.DetailList)
        //                if (eachDetail.Status == model.Status)
        //                {
        //                    newticketlist.Add(eachTicket);
        //                }
        //        }

        //        ticketList = newticketlist;

        //    }

        //    if (model.Complexity != null)
        //    {
        //        List<Ticket> newticketlist = null;

        //        foreach (Ticket eachTicket in ticketList)
        //        {
        //            foreach (Detail eachDetail in eachTicket.DetailList)
        //                if (eachDetail.Complexity == model.Complexity)
        //                {
        //                    newticketlist.Add(eachTicket);
        //                }
        //        }

        //    }
        //    model.TicketList = ticketList.ToList<Ticket>();

        //    return View(model);*/
        //}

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