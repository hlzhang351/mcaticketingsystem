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
    public class DetailController : Controller
    {
        private IDetailRepo detailRepoInterface;
        private ITicketRepo ticketRepoInterface;
        private readonly ApplicationDbContext database;

        public DetailController(ApplicationDbContext dbContext, IDetailRepo detailRepoInterface, ITicketRepo ticketRepoInterface)
        {
            this.database = dbContext;
            this.detailRepoInterface = detailRepoInterface;
            this.ticketRepoInterface = ticketRepoInterface;
        }


        /*[HttpGet]
        public IActionResult SearchDetails()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SearchDetails(int? ticketID)
        {
            List<Detail> detailList =
                detailRepoInterface.SearchDetails(ticketID);

            return View(detailList);
        }*/
        public void PopulateDropDownList()
        {
            ViewData["DetailList"] =
                new SelectList(detailRepoInterface.ListAllDetails(),
                "DetailID");
            ViewData["TicketList"] =
                new SelectList(ticketRepoInterface.ListTicketDetails(),
                "TicketID");
        }
        public int ValidateUser(out string userID)//output parameter
        {
            userID = null;
            int detailID = 0;

            if (User.Identity.IsAuthenticated)
            {
                userID = User.FindFirst(ClaimTypes.NameIdentifier).Value;
                if (User.IsInRole("IT"))
                {
                    detailID = detailRepoInterface.FindDetailOfIT(userID);
                }
            }//end outer if
            return detailID;
        }//end of ValidateUser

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
        public IActionResult AddNewDetail (SearchTicketViewModel searchTicketViewModel, int? ticketID)
        {
            if(ModelState.IsValid)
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

                return RedirectToAction("AddNewDetail");
            }
            else
            {
                return View(searchTicketViewModel);

            }
        }

        //public async Task AddDetailHelper(int? ticketID, Detail detail)
        //{
        //    await detailRepoInterface.AddDetail(ticketID, detail);
        //}



        /*public async Task<ActionResult> UpdateExistingDetail(Detail detail)
        {
            await detailRepoInterface.UpdateExistingDetail(detail);

            return RedirectToAction("ListAllDetails");
        }*/
    }
}
