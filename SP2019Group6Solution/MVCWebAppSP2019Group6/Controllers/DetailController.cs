using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCWebAppSP2019Group6.Data;
using MVCWebAppSP2019Group6.Models;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class DetailController : Controller
    {
        private readonly ApplicationDbContext database;

        public DetailController(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }

        public IActionResult ListDetails()
        {
            List<Detail> detailList = database.Details
                .Include(t => t.Ticket)
                .ToList<Detail>();

            return View(detailList);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}