using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        
        [HttpGet]
        public IActionResult SearchIssue()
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
                database.Issues;

            //if (model.Status != null)
            //{
            //    IssueList = IssueList
            //    .Where(.Status
            //    == model.Status);
            //}
            //if (model.IssuedType != null)
            //{
            //    issuedList = issuedList
            //       .Where(i=> i.Issue.IssueType
            //      == model.IssueType);//
            //}
            //model.IssueList = IssueList.ToList<Issue>();

            //return View();

        }


    }
}