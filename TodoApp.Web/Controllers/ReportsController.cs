using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ITimeTrackingService _timeTrackingService;

        public ReportsController(ITimeTrackingService timeTrackingService)
        {
            _timeTrackingService = timeTrackingService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> DailyReport(DateTime? date)
        {
            var userId = GetCurrentUserId();
            var reportDate = date ?? DateTime.Today;
            var startDate = reportDate.Date;
            var endDate = startDate.AddDays(1).AddTicks(-1);

            var dailyReport = await _timeTrackingService.GetDailyWorkReportAsync(userId, startDate, endDate);
            var totalWorkTime = await _timeTrackingService.GetTotalWorkTimeAsync(userId, startDate, endDate);

            ViewBag.ReportDate = reportDate;
            ViewBag.TotalWorkTime = totalWorkTime;
            ViewBag.DailyReport = dailyReport.FirstOrDefault();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> HourlyReport(DateTime? date)
        {
            var userId = GetCurrentUserId();
            var reportDate = date ?? DateTime.Today;

            var hourlyReport = await _timeTrackingService.GetHourlyWorkReportAsync(userId, reportDate);
            var totalWorkTime = await _timeTrackingService.GetTotalWorkTimeAsync(userId, reportDate.Date, reportDate.Date.AddDays(1).AddTicks(-1));

            ViewBag.ReportDate = reportDate;
            ViewBag.TotalWorkTime = totalWorkTime;
            ViewBag.HourlyReport = hourlyReport;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> MinuteReport(DateTime? date)
        {
            var userId = GetCurrentUserId();
            var reportDate = date ?? DateTime.Today;

            var minuteReport = await _timeTrackingService.GetMinuteWorkReportAsync(userId, reportDate);
            var totalWorkTime = await _timeTrackingService.GetTotalWorkTimeAsync(userId, reportDate.Date, reportDate.Date.AddDays(1).AddTicks(-1));

            ViewBag.ReportDate = reportDate;
            ViewBag.TotalWorkTime = totalWorkTime;
            ViewBag.MinuteReport = minuteReport;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> MonthlyReport(int? year)
        {
            var userId = GetCurrentUserId();
            var reportYear = year ?? DateTime.Now.Year;

            var monthlyReport = await _timeTrackingService.GetMonthlyWorkReportAsync(userId, reportYear);
            var totalWorkTime = await _timeTrackingService.GetTotalWorkTimeAsync(userId, 
                new DateTime(reportYear, 1, 1), 
                new DateTime(reportYear, 12, 31));

            ViewBag.ReportYear = reportYear;
            ViewBag.TotalWorkTime = totalWorkTime;
            ViewBag.MonthlyReport = monthlyReport;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDailyReportData(DateTime date)
        {
            var userId = GetCurrentUserId();
            var startDate = date.Date;
            var endDate = startDate.AddDays(1).AddTicks(-1);

            var dailyReport = await _timeTrackingService.GetDailyWorkReportAsync(userId, startDate, endDate);
            var report = dailyReport.FirstOrDefault();

            return Json(new
            {
                success = true,
                data = new
                {
                    date = date.ToString("yyyy-MM-dd"),
                    totalWorkTime = report?.TotalWorkTime.ToString(@"hh\:mm"),
                    tasksCompleted = report?.TasksCompleted,
                    taskDetails = report?.TaskDetails.Select(t => new
                    {
                        taskId = t.TaskId,
                        taskTitle = t.TaskTitle,
                        workTime = t.WorkTime.ToString(@"hh\:mm"),
                        status = t.Status
                    }).ToList()
                }
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetHourlyReportData(DateTime date)
        {
            var userId = GetCurrentUserId();
            var hourlyReport = await _timeTrackingService.GetHourlyWorkReportAsync(userId, date);

            return Json(new
            {
                success = true,
                data = hourlyReport.Select(h => new
                {
                    hour = h.Hour,
                    workTime = h.WorkTime.TotalMinutes, // For chart display
                    workTimeFormatted = h.WorkTime.ToString(@"hh\:mm"),
                    tasksInProgress = h.TasksInProgress,
                    taskTitles = h.TaskTitles
                }).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetMinuteReportData(DateTime date)
        {
            var userId = GetCurrentUserId();
            var minuteReport = await _timeTrackingService.GetMinuteWorkReportAsync(userId, date);

            return Json(new
            {
                success = true,
                data = minuteReport.Select(m => new
                {
                    time = m.Time.ToString("HH:mm"),
                    hour = m.Hour,
                    minute = m.Minute,
                    isWorking = m.IsWorking,
                    tasksInProgress = m.TasksInProgress,
                    taskTitles = m.TaskTitles
                }).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> DebugHourlyReport(DateTime? date)
        {
            var userId = GetCurrentUserId();
            var reportDate = date ?? DateTime.Today;
            
            var debugInfo = await _timeTrackingService.DebugUserTrackingsAsync(userId);
            var hourlyReport = await _timeTrackingService.GetHourlyWorkReportAsync(userId, reportDate);
            
            return Json(new
            {
                userId = userId,
                reportDate = reportDate,
                debugInfo = debugInfo,
                hourlyReport = hourlyReport.Select(h => new
                {
                    hour = h.Hour,
                    workTime = h.WorkTime.TotalMinutes,
                    workTimeFormatted = h.WorkTime.ToString(@"hh\:mm"),
                    tasksInProgress = h.TasksInProgress,
                    taskTitles = h.TaskTitles
                }).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetMonthlyReportData(int year)
        {
            var userId = GetCurrentUserId();
            var monthlyReport = await _timeTrackingService.GetMonthlyWorkReportAsync(userId, year);

            var monthNames = new[] { "ژانویه", "فوریه", "مارس", "آوریل", "مه", "ژوئن", 
                                    "ژوئیه", "اوت", "سپتامبر", "اکتبر", "نوامبر", "دسامبر" };

            return Json(new
            {
                success = true,
                data = monthlyReport.Select(m => new
                {
                    month = m.Month,
                    monthName = monthNames[m.Month - 1],
                    totalWorkTime = m.TotalWorkTime.TotalHours, // For chart display
                    totalWorkTimeFormatted = m.TotalWorkTime.ToString(@"hh\:mm"),
                    tasksCompleted = m.TasksCompleted
                }).ToList()
            });
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        }
    }
}

