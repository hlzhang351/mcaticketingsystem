using Microsoft.AspNetCore.Mvc;
using Moq;
using MVCWebAppSP2019Group6.Controllers;
using MVCWebAppSP2019Group6.Models;
using MVCWebAppSP2019Group6.Models.DetailModel;
using MVCWebAppSP2019Group6.Models.TicketModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnitTestProjectGroup6
{
    public class DetailUnitTest
    {

        private Mock<IDetailRepo> mockDetailRepo;
        private Mock<ITicketRepo> mockTicketRepo;
        private DetailController detailController;

        public DetailUnitTest()
        {
            mockDetailRepo = new Mock<IDetailRepo>();
            mockTicketRepo = new Mock<ITicketRepo>();
            detailController = new DetailController(mockDetailRepo.Object, mockTicketRepo.Object);
        }

        [Fact]
        public void ShouldAddDetail()
        {
            //1.Arrange

            Detail detail
                = new Detail
                {
                    DetailID = 1,
                    Status = "Finished",
                    Complexity = "Easy",
                    ActualTime = new TimeSpan(00, 30, 00),
                    EstimatedTime = new TimeSpan(00, 20, 00)
                };

            Detail addedDetail = null;

            mockDetailRepo.Setup(m => m.AddDetail(It.IsAny<Detail>()))
                .Returns(Task.CompletedTask)
                .Callback<Detail>(m => addedDetail = m);

            //2. Act

            var result = detailController.AddDetailHelper(detail);
            Detail expectedDetail = detail;

            //3. Assert
            Assert.Equal(expectedDetail.DetailID, addedDetail.DetailID);
            Assert.Equal(expectedDetail, addedDetail);
        }

        [Fact]
        public void ShouldUpdateExistingDetail()
        {
            //1.Arrange

            Detail detail
                = new Detail
                {
                    DetailID = 1,
                    Status = "Finished",
                    Complexity = "Easy",
                    ActualTime = new TimeSpan(00, 30, 00)
                };

            Detail updatedDetail = null;

            mockDetailRepo.Setup(m => m.AddDetail(It.IsAny<Detail>()))
                .Returns(Task.CompletedTask)
                .Callback<Detail>(m => updatedDetail = m);

            //2. Act
            var result = detailController.UpdateExistingDetail(detail);
            Detail expectedDetail = detail;
            //3. Assert
            Assert.Equal(expectedDetail.DetailID, updatedDetail.DetailID);
            Assert.Equal(expectedDetail, updatedDetail);
        }

        [Fact]
        public void ShouldReturnViewListAllDetails()
        {
            Mock<IDetailRepo> mockDetailRepo =
                new Mock<IDetailRepo>();

            List<Detail> mockDetailList =
                PopulateDetails();

            mockDetailRepo
                .Setup(m => m.ListAllDetails())
                .Returns(mockDetailList);

            IActionResult result =
                detailController.ListAllDetails();

            ViewResult viewResult
                = Assert.IsType<ViewResult>(result);

            List<Detail> viewResultModel
                = viewResult.Model as List<Detail>; 
            int actualNumberOfDetail = viewResultModel.Count;
            int expectedNumberOfDetail = mockDetailList.Count;

            Assert.Equal(expectedNumberOfDetail, actualNumberOfDetail);

            string expectedDetailStatus = "Finished";
            string actualDetailStatus = viewResultModel
                .Find(m => m.DetailID == 1)
                .Status;

            Assert.Equal(expectedDetailStatus, actualDetailStatus);

            expectedDetailStatus = "In Progress";
            actualDetailStatus = viewResultModel
                .Find(m => m.DetailID == 3)
                .Status;

            Assert.Equal(expectedDetailStatus, actualDetailStatus);

            Assert.StrictEqual<List<Detail>>(mockDetailList, viewResultModel);

        }



        /*[Fact]
        public void ShouldReturnViewSearchDetail()
        {
            {
                //1. Arrange
                Mock<IDetailRepo> mockDetailRepo =
                    new Mock<IDetailRepo>();

                List<Detail> mockDetailList =
                    PopulateDetails();

                int? ticketID = 2;

                mockDetailRepo
                    .Setup(m => m.SearchDetails(It.IsAny<Int32?>()))
                    .Returns(mockDetailList.FindAll(c => c.TicketID == ticketID));

                //2. Act
                DetailController detailController
                    = new DetailController(mockDetailRepo.Object);

                IActionResult result =
                    detailController.SearchDetails(ticketID);

                //3. Assert
                ViewResult viewResult
                    = Assert.IsType<ViewResult>(result);

                List<Detail> viewResultModel
                    = viewResult.Model as List<Detail>; 

                int actualNumberOfDetails = viewResultModel.Count;
                int expectedNumberOfDetails = 1;

                List<Detail> expectedDetailList =
                     mockDetailList
                     .FindAll(c => c.TicketID == ticketID);
       
                Assert.Equal(expectedNumberOfDetails, actualNumberOfDetails);
                Assert.Equal<List<Detail>>(expectedDetailList, viewResultModel);
            }

        }*/

        private List<Detail> PopulateDetails()
        {
            List<Detail> detailList = new List<Detail>();

            Detail detail
                = new Detail
                {
                    DetailID = 1,
                    Status = "Finished",
                    Complexity = "Easy",
                    ActualTime = new TimeSpan(00, 30, 00),
                    EstimatedTime = new TimeSpan(00, 20, 00),
                    TicketID = 1
                };
            detailList.Add(detail);

            detail
                = new Detail
                {
                    DetailID = 2,
                    Status = "Finished",
                    Complexity = "Easy",
                    ActualTime = new TimeSpan(00, 30, 00),
                    EstimatedTime = new TimeSpan(00, 20, 00),
                    TicketID = 2
                };
            detailList.Add(detail);

            detail
                = new Detail
                {
                    DetailID = 3,
                    Status = "In Progress",
                    Complexity = "Easy",
                    ActualTime = new TimeSpan(01, 00, 00),
                    EstimatedTime = new TimeSpan(00, 30, 00),
                    TicketID = 3
                };
            detailList.Add(detail);

            return detailList;
        }

    }
}
