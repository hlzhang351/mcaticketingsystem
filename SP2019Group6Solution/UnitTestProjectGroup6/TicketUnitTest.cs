using Microsoft.AspNetCore.Mvc;
using Moq;
using MVCWebAppSP2019Group6.Controllers;
using MVCWebAppSP2019Group6.Models;
using MVCWebAppSP2019Group6.Models.TicketModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnitTestProjectGroup6
{

}
//{
//    //Nick = Search 
//    //Helen = Add
//    //Rachel = Edit
//    public class TicketUnitTest
//    {
//        private Mock<ITicketRepo> mockTicketRepo;
//        private TicketController ticketController;

//        public TicketUnitTest()
//        {
//            //mockTicketRepo = new Mock<ITicketRepo>();
//            //ticketController
//            //    = new TicketController(mockTicketRepo.Object);
//        }

//        [Fact]
//        public async Task ShouldDeleteTicket()
//        {
//            mockTicketRepo.Setup(
//                repo => repo.DeleteTicket(
//                    It.IsAny<Nullable<Int32>>()
//                    )
//                    )
//                    .Returns(Task.CompletedTask);
//            int? ticketID = 1;
//            await ticketController.DeleteTicketHelper(ticketID);
//            mockTicketRepo.Verify(
//                m => m.DeleteTicket(
//                    It.IsAny<Nullable<Int32>>()
//                ),
//                Times.Once
//                );
//        }
//        [Fact]
//        public void ShouldAddATicket()
//        {
//            //1.Arrange
//            Mock<ITicketRepo> mockTicketRepo = new Mock<ITicketRepo>();

//            Ticket ticket
//                    = new Ticket
//                    {
//                        TicketID = 1,
//                        StartDate = new DateTime(2019, 1, 1),
//                        EndDate = new DateTime(2019, 1, 2),
//                        Note = "Computer is slow after installing McAfee software.",
//                        IssueType = "Software"
//                    };

//            Ticket addedTicket = null;

//            mockTicketRepo.Setup(m => m.AddTicket(It.IsAny<Ticket>()))
//                .Returns(Task.CompletedTask)
//                .Callback<Ticket>(m => addedTicket = m);

//            //2. Act
//            //TicketController ticketController
//            //    = new TicketController(mockTicketRepo.Object);

//            var result = ticketController.AddTicket(ticket);
//            Ticket expectedTicket = ticket;
//            //3. Assert
//            Assert.Equal(expectedTicket.TicketID, addedTicket.TicketID);
//            Assert.Equal(expectedTicket, addedTicket);
//        }

//        [Fact]
//        public void ShouldEditTicket()
//        {
//            //1.Arrange
//            Mock<ITicketRepo> mockTicketRepo = new Mock<ITicketRepo>();

//            Ticket ticket
//                    = new Ticket
//                    {
//                        TicketID = 1,
//                        StartDate = new DateTime(2019, 1, 1),
//                        EndDate = new DateTime(2019, 1, 2),
//                        Note = "Computer is slow after installing McAfee software.",
//                        IssueType = "Software"
//                    };

//            Ticket editedTicket = null;

//            mockTicketRepo.Setup(m => m.EditTicket(It.IsAny<Ticket>()))
//                .Returns(Task.CompletedTask)
//                .Callback<Ticket>(m => editedTicket = m);

//            //2. Act
//            //TicketController ticketController
//            //    = new TicketController(mockTicketRepo.Object);

//            var result = ticketController.EditTicket(ticket);
//            Ticket expectedTicket = ticket;
//            //3. Assert
//            Assert.Equal(expectedTicket.TicketID, editedTicket.TicketID);
//            Assert.Equal(expectedTicket, editedTicket);
//        }

//        [Fact]
//        public void ShouldReturnViewListAllTickets()
//        {

//            Mock<ITicketRepo> mockTicketRepo =
//                new Mock<ITicketRepo>();

//            List<Ticket> mockTicketList =
//                PopulateTickets();

//            mockTicketRepo
//                .Setup(m => m.ListTicketDetails())
//                .Returns(mockTicketList);

//            //TicketController ticketController
//            //    = new TicketController(mockTicketRepo.Object);

//            IActionResult result =
//                ticketController.ListTicketDetails();

//            ViewResult viewResult
//                = Assert.IsType<ViewResult>(result);

//            List<Ticket> viewResultModel
//                = viewResult.Model as List<Ticket>;

//            int actualNumberOfTickets = viewResultModel.Count;
//            int expectedNumberOfTickets = mockTicketList.Count;

//            Assert.Equal(expectedNumberOfTickets, actualNumberOfTickets);

//            int expectedTicketID = 1;
//            int actualTicketID = viewResultModel
//                .Find(m => m.TicketID == 1).TicketID;

//            Assert.Equal(expectedTicketID, actualTicketID);

//            //expectedTicketID = 2;
//            //actualTicketID = viewResultModel
//            //    .Find(m => m.TicketID == 2).TicketID;

//            //Assert.Equal(expectedTicketID, actualTicketID);

//            Assert.StrictEqual<List<Ticket>>(mockTicketList, viewResultModel);

//        }

       

//        [Fact] //What helps application decide this a test
//        public void ShouldReturnViewSearchTickets()
//        {

//            Mock<ITicketRepo> mockTicketRepo =
//                new Mock<ITicketRepo>();

//            List<Ticket> mockTicketList =
//                PopulateTickets();

//            int? ticketID = 1;

//            mockTicketRepo
//                .Setup(m => m.SearchTickets(It.IsAny<Int32?>()))
//                .Returns(mockTicketList.FindAll(t => t.TicketID == ticketID));

//            //TicketController ticketController
//            //    = new TicketController(mockTicketRepo.Object); //Constructing a TicketController object

//            //IActionResult result =
//            //        ticketController.SearchTickets(ticketID);

//            //ViewResult viewResult
//            //    = Assert.IsType<ViewResult>(result);

//            //List<Ticket> viewResultModel
//            //    = viewResult.Model as List<Ticket>; //Casting - telling .NET that this model is going to be a list of Ticket

//            int actualNumberOfTickets = 0;/*viewResultModel.Count;*/
//            int expectedNumberOfTickets = mockTicketList.Count;

//            List<Ticket> expectedTicketList = mockTicketList.FindAll(t => t.TicketID == ticketID);

//            Assert.Equal(expectedNumberOfTickets, actualNumberOfTickets);
//            //Assert.Equal<List<Ticket>>(expectedTicketList, viewResultModel);

//        }

//        private List<Ticket> PopulateTickets()
//        {
//            List<Ticket> ticketList = new List<Ticket>();

//            Ticket ticket
//                    = new Ticket
//                    {
//                        TicketID = 1,
//                        StartDate = new DateTime(2019, 1, 1),
//                        EndDate = new DateTime(2019, 1, 2),
//                        Note = "Computer is slow after installing McAfee software.",
//                        IssueType = "Software"
//                    };
//            ticketList.Add(ticket);

//            //ticket
//            //    = new Ticket
//            //    {
//            //        TicketID = 2,
//            //        StartDate = new DateTime(2019, 2, 17),
//            //        EndDate = new DateTime(2019, 2, 20),
//            //        Note = "Application is being wonky and laggy.",
//            //        IssueType = "Software"
//            //    };
//            //ticketList.Add(ticket);

//            //ticket
//            //    = new Ticket
//            //    {
//            //        TicketID = 3,
//            //        StartDate = new DateTime(2019, 1, 18),
//            //        EndDate = new DateTime(2019, 2, 2),
//            //        Note = "Battery is not holding charge",
//            //        IssueType = "Hardware"
//            //    };
//            //ticketList.Add(ticket);

//            return ticketList;
//        }

//    }
//}
