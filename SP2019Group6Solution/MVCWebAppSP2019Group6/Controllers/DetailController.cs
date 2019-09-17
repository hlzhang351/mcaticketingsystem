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
using MVCWebAppSP2019Group6.Models.DetailModel;
using MVCWebAppSP2019Group6.ViewModels;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class DetailController : Controller
    {
        private IDetailRepo detailRepoInterface;

        public DetailController(IDetailRepo detailRepoInterface)
        {
            this.detailRepoInterface = detailRepoInterface;
        }

        public IActionResult ListAllDetails()
        {
            List<Detail> detailList
                  = detailRepoInterface.ListAllDetails();

            return View(detailList);
        }

        [HttpGet]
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
        }
        [HttpGet]
        public IActionResult AddDetail()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AddDetail(Detail detail)
        {
            await detailRepoInterface.AddDetail(detail);

            return RedirectToAction("ListAllDetails");
        }

        [HttpGet]
        public IActionResult EditDetail()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> EditDetail(Detail detail)
        {
            await detailRepoInterface.EditDetail(detail);

            return RedirectToAction("ListAllDetails");
        }

    }
}
