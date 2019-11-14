using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models.ApplicationUserModel
{
    public interface IStaffRepo
    {
        List<Staff> ListAllStaffs();
    }
}
