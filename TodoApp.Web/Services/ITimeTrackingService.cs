using TodoApp.Data.Entities;

namespace TodoApp.Web.Services
{
    public interface ITimeTrackingService
    {
        Task<bool> ChangeTaskStatusAsync(int taskId, int newStatusId, string? notes = null);
        Task<TimeSpan> CalculateWorkTimeAsync(int taskId);
        Task<List<DailyWorkReport>> GetDailyWorkReportAsync(int userId, DateTime startDate, DateTime endDate);
        Task<List<HourlyWorkReport>> GetHourlyWorkReportAsync(int userId, DateTime date);
        Task<List<MinuteWorkReport>> GetMinuteWorkReportAsync(int userId, DateTime date);
        Task<List<MonthlyWorkReport>> GetMonthlyWorkReportAsync(int userId, int year);
        Task<TimeSpan> GetTotalWorkTimeAsync(int userId, DateTime startDate, DateTime endDate);
        Task<List<TaskTimeTracking>> GetTaskTimeTrackingsAsync(int taskId);
        Task<object> DebugUserTrackingsAsync(int userId);
    }

    public class DailyWorkReport
    {
        public DateTime Date { get; set; }
        public TimeSpan TotalWorkTime { get; set; }
        public int TasksCompleted { get; set; }
        public List<TaskWorkDetail> TaskDetails { get; set; } = new List<TaskWorkDetail>();
    }

    public class HourlyWorkReport
    {
        public int Hour { get; set; }
        public TimeSpan WorkTime { get; set; }
        public int TasksInProgress { get; set; }
        public List<string> TaskTitles { get; set; } = new List<string>();
    }

    public class MinuteWorkReport
    {
        public DateTime Time { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }
        public bool IsWorking { get; set; }
        public int TasksInProgress { get; set; }
        public List<string> TaskTitles { get; set; } = new List<string>();
    }

    public class MonthlyWorkReport
    {
        public int Month { get; set; }
        public TimeSpan TotalWorkTime { get; set; }
        public int TasksCompleted { get; set; }
    }

    public class TaskWorkDetail
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public TimeSpan WorkTime { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}

