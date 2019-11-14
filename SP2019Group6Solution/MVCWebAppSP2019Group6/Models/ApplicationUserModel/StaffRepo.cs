using MVCWebAppSP2019Group6.Data;
using MVCWebAppSP2019Group6.Models.ApplicationUserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models.ApplicationUserModel
{
    public class StaffRepo : IStaffRepo
    {
        private ApplicationDbContext database;

        public StaffRepo(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }

        public List<Staff> ListAllStaffs()
        {

            List<Staff> staffList = database.Staffs
                .ToList<Staff>();

            return staffList;

        }



    }

}