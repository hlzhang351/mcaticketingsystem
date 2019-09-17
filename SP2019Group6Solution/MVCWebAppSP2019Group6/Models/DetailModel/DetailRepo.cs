using Microsoft.EntityFrameworkCore;
using MVCWebAppSP2019Group6.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models.DetailModel
{
    public class DetailRepo : IDetailRepo
    {
        private ApplicationDbContext database;

        public DetailRepo(ApplicationDbContext dbContext)
        {
            database = dbContext;
        }
        public Task AddDetail(Detail detail)
        {
            database.Details.AddAsync(detail);
            return database.SaveChangesAsync();
        }

        public Task EditDetail(Detail detail)
        {
            database.Details.Update(detail);
            return database.SaveChangesAsync();
        }

        public Task DeleteDetail(int detailID)
        {
            //Why not?
            //database.Crops.FindAsync(cropID);
            Detail detail = database.Details.Find(detailID);//will complain if use FindAsync
            database.Details.Remove(detail);
            return database.SaveChangesAsync();
        }

        public List<Detail> ListAllDetails()
        {
            List<Detail> detailList
                = database.Details
                .Include(d => d.Ticket)
                .ToList<Detail>();

            return detailList;
        }

        public List<Detail> SearchDetails(int? ticketID)
        {
            List<Detail> detailList
                = database.Details
                .Where(d => d.TicketID == ticketID)
                .Include(d => d.Ticket)
                .ToList<Detail>();

            return detailList;
        }
    }
}
