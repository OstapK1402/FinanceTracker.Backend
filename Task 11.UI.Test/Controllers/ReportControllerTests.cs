using Microsoft.VisualStudio.TestTools.UnitTesting;
using Task_11.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Task_11.BLL.Interfaces.IServices;
using Microsoft.AspNetCore.RequestDecompression;
using Microsoft.AspNetCore.Mvc;
using Task_11.BLL.Models.DTO;
using Task_11.BLL.Services;
using Task_11.BLL.Models.Report;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task_11.Controllers.Tests
{
    [TestClass()]
    public class ReportControllerTests
    {
        private CancellationToken token;
        private Mock<IDailyReportService> _dailyReportService;
        private Mock<IPeriodReportService> _periodReportService;
        private ReportController _reportController;

        [TestInitialize]
        public void Setup()
        {
            token = CancellationToken.None;
            _dailyReportService = new Mock<IDailyReportService>();
            _periodReportService = new Mock<IPeriodReportService>();
            _reportController = new ReportController(_dailyReportService.Object, _periodReportService.Object);
        }

        [TestMethod()]
        public async Task GetDailyReportByDate_Get_InvalidDate_ReturnsBadRequest()
        {
            //arrange
            var date = DateTime.MinValue;

            //act
            var result = await _reportController.GetDailyReportByDate(token, date);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("The date is incorrect", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task GetDailyReportByDate_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            var date = DateTime.Now;
            _dailyReportService.Setup(service => service.GetDailyReport(date, token))
                                        .ReturnsAsync(new DailyReport());
            _reportController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _reportController.GetDailyReportByDate(token, date);

            //assert
            _dailyReportService.Verify(service => service.GetDailyReport(date, token), Times.Once);

            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);

            var serializableError = badRequestResult.Value as SerializableError;
            Assert.IsNotNull(serializableError);
            Assert.IsTrue(serializableError.ContainsKey("Test"));
            Assert.AreEqual(1, serializableError.Count);
        }

        [TestMethod()]
        public async Task GetDailyReportByDate_Get_Success_ReturnsOkWithDailyReport()
        {
            //arrange
            var date = DateTime.Today;

            var dailyReport = new DailyReport { ReportDate = date, TotalIncome = 1200, TotalExpenses = -850 };

            _dailyReportService.Setup(service => service.GetDailyReport(date, token))
                                        .ReturnsAsync(dailyReport);

            //act
            var result = await _reportController.GetDailyReportByDate(token, date);

            //assert
            _dailyReportService.Verify(service => service.GetDailyReport(date, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var model = okResult.Value as DailyReport;
            Assert.IsNotNull(model);
            Assert.AreEqual(dailyReport.ReportDate, model.ReportDate);
            Assert.AreEqual(dailyReport.TotalIncome, model.TotalIncome);
            Assert.AreEqual(dailyReport.TotalExpenses, model.TotalExpenses);
        }

        [TestMethod()]
        public async Task GetDailyReportByPeriod_Get_InvalidDate_ReturnsBadRequest()
        {
            //arrange
            var startDate = DateTime.MinValue;
            var endDate = DateTime.MinValue;

            //act
            var result = await _reportController.GetDailyReportByPeriod(token, endDate, startDate);

            //assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
            Assert.AreEqual("Start date or end date is incorrect", badRequestResult.Value);
        }

        [TestMethod()]
        public async Task GetDailyReportByPeriod_Get_InvalidModel_ReturnsBadRequest()
        {
            //arrange
            var startDate = new DateTime(2024, 1, 1); ;
            var endDate = DateTime.Today;
            _periodReportService.Setup(service => service.GetPeriodReport(startDate, endDate, token))
                                        .ReturnsAsync(new PeriodReport());
            _reportController.ModelState.AddModelError("Test", "Invalid Model");

            //act
            var result = await _reportController.GetDailyReportByPeriod(token, startDate, endDate);

            //assert
            _periodReportService.Verify(service => service.GetPeriodReport(startDate, endDate, token), Times.Once);

            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);

            var serializableError = badRequestResult.Value as SerializableError;
            Assert.IsNotNull(serializableError);
            Assert.IsTrue(serializableError.ContainsKey("Test"));
            Assert.AreEqual(1, serializableError.Count);
        }

        [TestMethod()]
        public async Task GetDailyReportByPeriod_Get_Success_ReturnsOkWithPeriodReport()
        {
            //arrange
            var startDate = new DateTime(2024, 1, 1); ;
            var endDate = DateTime.Today;

            var periodReport = new PeriodReport {StartDate = startDate, EndDate = endDate, TotalExpenses = 10000, TotalIncome = -8500 };

            _periodReportService.Setup(service => service.GetPeriodReport(startDate, endDate, token))
                                        .ReturnsAsync(periodReport);

            //act
            var result = await _reportController.GetDailyReportByPeriod(token, startDate, endDate);

            //assert
            _periodReportService.Verify(service => service.GetPeriodReport(startDate, endDate, token), Times.Once);

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);

            var model = okResult.Value as PeriodReport;
            Assert.IsNotNull(model);
            Assert.AreEqual(periodReport.StartDate, model.StartDate);
            Assert.AreEqual(periodReport.EndDate, model.EndDate);
            Assert.AreEqual(periodReport.TotalIncome, model.TotalIncome);
            Assert.AreEqual(periodReport.TotalExpenses, model.TotalExpenses);
        }
    }
}