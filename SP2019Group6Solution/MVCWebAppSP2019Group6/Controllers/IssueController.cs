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
    public class IssueController : Controller
    {

        private readonly ApplicationDbContext database;

        public IssueController(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }

        public IActionResult ListIssues()
        {
            List<Issue> issueList = database.Issues
                .Include(t => t.Ticket)
                .ToList<Issue>();

            return View(issueList);
        }

        //[HttpGet]
        //public IActionResult SearchIssue()
        //{
        //    ViewData["IssueList"] = new SelectList(database.Issues, "IssueID");

        //    SearchIssueViewModel model = new SearchIssueViewModel();


        //    return View();


        //}

        //[HttpPost]

        //public IActionResult SearchIssue(SearchIssueViewModel model)
        //{

        //    ViewData["IssueList"]
        //        = new SelectList(database.Issues, "IssueID");

        //    IQueryable<Issue> issueList =
        //        database.Issues.Include(t => t.Ticket).ThenInclude(s => s.Staff);

        //    model.IssueList = issueList.ToList<Issue>();

        //    if (model.StaffID != null)
        //    {
        //        issueList = issueList.Where(t => t.Ticket.StaffID == model.StaffID);
        //    }

        //    if (model.TicketID != null)
        //    {
        //        issueList = issueList.Where(t => t.Ticket.TicketID == model.TicketID);
        //    }

        //    if (model.StartSearchDate.Value != null)
        //    {
        //        issueList = issueList.Where(d => d.Ticket.StartDate.Date >= model.StartSearchDate.Value.Date);
        //    }

            /*if (model.EndSearchDate.Value != null)
            {
                issueList = issueList.Where(d => d.Ticket.EndDate.Date >= model.EndSearchDate.Value.Date);
            }*/
            //model.IssueList = issueList.ToList<Issue>();

            //return View(model);

        //}
    }
}