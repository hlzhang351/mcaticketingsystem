using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCWebAppSP2019Group6.Data;
using MVCWebAppSP2019Group6.Models;

namespace MVCWebAppSP2019Group6.Controllers
{
    public class AppUsersController : Controller
    {
        private ApplicationDbContext database;
        private UserManager<ApplicationUser> userManager;
        private RoleManager<IdentityRole> roleManager;

        public AppUsersController(ApplicationDbContext database,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            this.database = database;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        //JavaScript Object Notation (JSON)
        public string GetCurrentRoles(string id)
        {
            string jsonData = null;

            var userRoleList = //LINQ for SQL
                from UR in database.UserRoles
                join R in database.Roles
                on UR.RoleId equals R.Id
                where UR.UserId == id
                select new { R.Id, R.Name };

            jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(userRoleList);

            return jsonData;
        }

        public string GetAvailableRoles(string id)
        {
            string jsonData = null;

            var availableRoleList = //LINQ for SQL
                from R in database.Roles
                where !
                (
                    from UR in database.UserRoles
                    where UR.UserId == id
                    select UR.RoleId
                )
                .Contains(R.Id)
                select new { R.Id, R.Name };



            jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(availableRoleList);

            return jsonData;
        }//end GetAvailableRoles

        [HttpGet]
        public IActionResult AssignAppUserRoles()
        {
            ViewData["AppUsers"] = new SelectList(
                database.ApplicationUsers
                .OrderBy(a => a.LastName)
                .ToList<ApplicationUser>(), "Id", "FullName"
                );

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignAppUserRoles(string submitButton)
        {
            string userID = Request.Form["ddlAppUsers"].ToString();
            ApplicationUser user = database.ApplicationUsers.Find(userID);
            List<string> selectedRoles = new List<string>();

            if (submitButton == "AddRoles")
            {
                selectedRoles = Request.Form["availableRoles"].ToList();
                selectedRoles = selectedRoles.ConvertAll(s => s.Trim());
                await userManager.AddToRolesAsync(user, selectedRoles);
            }

            else if (submitButton == "RemoveRoles")
            {
                selectedRoles = Request.Form["currentRoles"].ToList();
                selectedRoles = selectedRoles.ConvertAll(s => s.Trim());
                await userManager.RemoveFromRolesAsync(user, selectedRoles);
            }


            ViewData["AppUsers"] = new SelectList(
                database.ApplicationUsers
                .OrderBy(a => a.LastName)
                .ToList<ApplicationUser>(), "Id", "FullName", userID/*, "FullName"*/
                );


            return View();
        }


    }//end class
}//end namespace