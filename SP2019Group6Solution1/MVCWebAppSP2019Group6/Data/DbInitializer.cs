using MVCWebAppSP2019Group6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Data
{
    public class DbInitializer
    {
        public static void Initialize(ApplicationDbContext database)
        {

			if (!database.Staffs.Any())
			{
				 Staff staff = new Staff
				{
					FirstName = "John",
					LastName = "Doe",
					StaffRole = "Manager",
					Email = "johndoe@email.com",
					Phone = "13045468789"
				};
				database.Staffs.Add(staff);

				staff = new Staff
				{
					FirstName = "Jane",
					LastName = "Doe",
					StaffRole = "IT Tech",
					Email = "janedoe@email.com",
					Phone = "13045436789"
				};
				database.Staffs.Add(staff);

				staff = new Staff
				{
					FirstName = "James",
					LastName = "Peach",
					StaffRole = "IT Tech",
					Email = "jamespeach@email.com",
					Phone = "13043445490"
				};
				database.Staffs.Add(staff);

				database.SaveChanges();
			}

        }
    }
}
