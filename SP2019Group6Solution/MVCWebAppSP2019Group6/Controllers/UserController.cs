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
    public class UserController : Controller
    {
        private ApplicationDbContext database;

        public UserController(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }

        public IActionResult ListAllUsers()
        {
            List<ApplicationUser> applicationUserList
                  = database.ApplicationUsers
                  .ToList<ApplicationUser>();

            return View(applicationUserList);
        }

    }
}