using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.Models.DetailModel
{
    public interface IDetailRepo
    {
        IQueryable<Detail> DetailList { get;}
        List<Detail> ListAllDetails();
        //List<Detail> SearchDetails(int? detailID);

        Task AddDetail(int? ticketID, Detail detail);

        Task UpdateExistingDetail(Detail detail);

        int FindDetailOfIT(string ITID);
    }
}
