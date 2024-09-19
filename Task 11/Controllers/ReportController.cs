using Microsoft.AspNetCore.Mvc;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.Report;

namespace Task_11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : Controller
    {
        private readonly IDailyReportService _dailyReportService;
        private readonly IPeriodReportService _periodReportService;

        public ReportController(IDailyReportService dailyReportService, IPeriodReportService periodReportService)
        {
            _dailyReportService = dailyReportService;
            _periodReportService = periodReportService;
        }

        [HttpGet("{date}")]
        [ProducesResponseType(200, Type = typeof(DailyReport))]
        public async Task<IActionResult> GetDailyReportByDate(CancellationToken token, DateTime date)
        {
            if (date == DateTime.MinValue)
            {
                return BadRequest("The date is incorrect");
            }

            var report = await _dailyReportService.GetDailyReport(date, token);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(report);
        }

        [HttpGet("by-period")]
        [ProducesResponseType(200, Type = typeof(DailyReport))]
        public async Task<IActionResult> GetDailyReportByPeriod(CancellationToken token,[FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate == DateTime.MinValue || endDate == DateTime.MinValue)
            {
                return BadRequest("Start date or end date is incorrect");
            }

            var report = await _periodReportService.GetPeriodReport(startDate, endDate, token);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(report);
        }
    }
}
