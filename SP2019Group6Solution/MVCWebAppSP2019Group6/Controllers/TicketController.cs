using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MVCWebAppSP2019Group6.Data;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext database;

        public TicketController(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }

        [HttpGet]
        public IActionResult SearchTicketIssue()
        {
            ViewData["IssueList"]
                = new SelectList(database.Issues, "IssueID");

            SearchIssueViewModel
            model = new SearchIssueViewModel();


            return View();


        }

        [HttpPost]

        public IActionResult SearchIssue(SearchIssueViewModel model)
        {

            ViewData["IssueList"]
                = new SelectList(database.Issues, "IssueID");

            IQueryable<Issue> IssueList =
                database.Issues.Include(t => t.TicketID);

            if (model.TicketID != null)
            {
                IssueList = IssueList
                .Where(
                == model.Status);
            }

            model.IssueList = IssueList.ToList<Issue>();

            return View();

        }

        public IActionResult Index()
        {
            return View();
        }
    }
}