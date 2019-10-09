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

        public DetailController(IDetailRepo detailRepoInterface, ITicketRepo ticketRepoInterface)
        {
            this.detailRepoInterface = detailRepoInterface;
            this.ticketRepoInterface = ticketRepoInterface;
        }

        public IActionResult ListAllDetails()
        {
            List<Detail> detailList
                  = detailRepoInterface.ListAllDetails();

            return View(detailList);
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
        public IActionResult AddNewDetail()
        {
            PopulateDropDownList();
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AddDetail
            (Detail detail)
        {
            await detailRepoInterface.AddDetail(detail);

            return RedirectToAction("ListAllDetails");
        }

        public async Task AddDetailHelper(Detail detail)
        {
            await detailRepoInterface.AddDetail(detail);
        }



        public async Task<ActionResult> UpdateExistingDetail(Detail detail)
        {
            await detailRepoInterface.UpdateExistingDetail(detail);

            return RedirectToAction("ListAllDetails");
        }
    }
}
