using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MVCWebAppSP2019Group6.Data;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class StaffController : Controller
    {
        private ApplicationDbContext database;

        public IActionResult Index()
  
        {

           


            return View();
        }
    }
}