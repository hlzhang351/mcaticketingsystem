using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models
{

    public class ApplicationUser: IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<Ticket> TicketList { get; set; }
        public List<Detail> DetailList { get; set; }


        public ApplicationUser(string firstname, string lastname, string email, string phone, string password)
        {
            this.FirstName = firstname;
            this.LastName = lastname;
            this.Email = email;
            this.PhoneNumber = phone;
            this.UserName = email;

            //does not store passwords in plain text
            //Hash is encrypted. encryption works with hashs and hashs are encryption ways. spits data out but doesn't do reverse. store results of hashes instead of the actual password
            PasswordHasher<ApplicationUser> passwordHasher = new PasswordHasher<ApplicationUser>();

            this.PasswordHash = passwordHasher.HashPassword(this, password);
            this.SecurityStamp = Guid.NewGuid().ToString();

        }
        public ApplicationUser()
        {

        }
        //public static List<ApplicationUser> PopulateUsers()
        //{
        //    List<ApplicationUser> listUsers = new List<ApplicationUser>();

        //    ApplicationUser applicationUser = new ApplicationUser("", "", "", "", "");
        //    listUsers.Add(applicationUser);

        //    return listUsers;
        //}
        

    }
}
