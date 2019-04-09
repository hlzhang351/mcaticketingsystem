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
        //public IActionResult ListAllStaffTickets()
        //{
        //    List<Staff> staffList
        //        = database.Staffs.Include(c => c.Ticket).ToList<Staff>();

        //    return View(staffList);
        //}
        //public IActionResult CreateTicket()
        //{
        //    List<Staff> staffList
        //        = database.Staffs.Include(t => t.Ticket).ToList<Staff>();

        //    return View(staffList);
        //}
        public IActionResult Index()
        {
            return View();
        }
    }
}