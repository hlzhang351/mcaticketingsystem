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
    public class StaffController : Controller
    {
        private ApplicationDbContext database;

        public StaffController(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }
        [HttpGet]
        public IActionResult SearchStaff()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SearchStaff(int ticketID)
        {
            return View();
        }
        
        public IActionResult ListAllStaff()
        {
            List<Staff> staffList
                  = database.Staffs
                  .Include(a => a.ApplicationUser)
                  .ToList<Staff>();

            return View(staffList);
        }

        public IActionResult ListTicketsthatIssuedByStaff()
        {
            List<Staff> staffList
                = database.Staffs.Include(s => s.IssuedByList).ThenInclude(s => s.Ticket).ToList<Staff>();
            return View(staffList);
        }
    }
}