using Microsoft.AspNetCore.Mvc;
using Moq;
using MVCWebAppSP2019Group6.Controllers;
using MVCWebAppSP2019Group6.Models;
using MVCWebAppSP2019Group6.Models.TicketModel;
using System;
using System.Collections.Generic;
using Xunit;

namespace UnitTestProjectGroup6
{
    public class TicketUnitTest
    {
        [Fact]
        public void ShouldReturnViewListAllTickets()
        {

            Mock<ITicketRepo> mockTicketRepo =
                new Mock<ITicketRepo>();

            List<Ticket> mockTicketList =
                PopulateTickets();

            mockTicketRepo
                .Setup(m => m.ListTicketDetails())
                .Returns(mockTicketList);

            TicketController ticketController
                = new TicketController(mockTicketRepo.Object);

            IActionResult result =
                ticketController.ListTicketDetails();
        }

        private List<Ticket> PopulateTickets()
        {
            List<Ticket> ticketList = new List<Ticket>();

            Ticket ticket
                    = new Ticket
                    {
                        StartDate = new DateTime(2019, 1, 1),
                        EndDate = new DateTime(2019, 1, 2),
                        Note = "Computer is slow after installing McAfee software.",
                        IssueType = "Software"
                    };
            ticketList.Add(ticket);

            ticket
                = new Ticket
                {
                    StartDate = new DateTime(2019, 2, 17),
                    EndDate = new DateTime(2019, 2, 20),
                    Note = "Application is being wonky and laggy.",
                    IssueType = "Software"
                };
            ticketList.Add(ticket);

            ticket
                = new Ticket
                {
                    StartDate = new DateTime(2019, 1, 18),
                    EndDate = new DateTime(2019, 2, 2),
                    Note = "Battery is not holding charge",
                    IssueType = "Hardware"
                };
            ticketList.Add(ticket);

            return ticketList;
        }

    }
}
