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
        public Task AddDetail(int? ticketID, Detail detail)
        {
            detail =
                database.Details.Find(ticketID);

            database.Details.AddAsync(detail);
            return database.SaveChangesAsync();
        }

        public Task UpdateExistingDetail(Detail detail)
        {
            database.Details.AddAsync(detail);
            return database.SaveChangesAsync();
        }

        public IQueryable<Detail> DetailList
        {
            get
            {
                IQueryable<Detail> detaiList =
                    database.Details
                    .Include(d => d.Ticket);

                return detaiList;
            }
        }

        public List<Detail> ListAllDetails()
        {
            List<Detail> detailList
                = database.Details
                .Include(d => d.Ticket)
                .ToList<Detail>();

            return detailList;
        }

        //public List<Detail> SearchDetails(int? ticketID)
        //{
        //    List<Detail> detailList
        //        = database.Details
        //        .Where(d => d.TicketID == ticketID)
        //        .Include(d => d.Ticket)
        //        .ToList<Detail>();

        //    return detailList;
        //}

        public int FindDetailOfIT(string ITID)
        {
            int detailID = database.Details.Find(ITID).DetailID;
            return detailID;
        }
    }
}
