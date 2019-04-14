using MVCWebAppSP2019Group6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCWebAppSP2019Group6.ViewModels
{
    public class SearchIssueViewModel
    {
        public int IssueID { get; set; }

        public string Status { get; set; }

        public List<Issue> IssueList { get; set; }
    }
}
