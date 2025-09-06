using Microsoft.EntityFrameworkCore;
using TodoApp.Data.Context;
using TodoApp.Data.Entities;
using TodoApp.Data.UnitOfWork;

namespace TodoApp.Web.Services
{
    public class TimeTrackingService : ITimeTrackingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly TodoAppDbContext _context;

        public TimeTrackingService(IUnitOfWork unitOfWork, TodoAppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<bool> ChangeTaskStatusAsync(int taskId, int newStatusId, string? notes = null)
        {
            var task = await _unitOfWork.TodoTasks.GetByIdAsync(taskId);
            if (task == null) return false;

            var newStatus = await _unitOfWork.TaskStatuses.GetByIdAsync(newStatusId);
            if (newStatus == null) return false;

            var oldStatusId = task.StatusId;
            var now = DateTime.UtcNow;

            // If changing from "In Progress" (2) to another status, end the current tracking
            if (oldStatusId == 2)
            {
                var currentTracking = await _context.TaskTimeTrackings
                    .FirstOrDefaultAsync(t => t.TodoTaskId == taskId && t.StatusId == 2 && t.EndTime == null);

                if (currentTracking != null)
                {
                    currentTracking.EndTime = now;
                    currentTracking.Duration = CalculateWorkTime(currentTracking.StartTime, now);
                    await _unitOfWork.TaskTimeTrackings.UpdateAsync(currentTracking);
                    
                    // Update total work time for the task
                    task.TotalWorkTime = (task.TotalWorkTime ?? TimeSpan.Zero) + currentTracking.Duration;
                }
            }

            // Update task properties based on new status
            if (newStatusId == 2) // In Progress
            {
                if (oldStatusId != 2) // Only set StartedAt if not already in progress
                {
                    task.StartedAt = now;
                }
                task.CompletedAt = null;
                task.IsComplete = false;
                
                // Create new tracking entry for In Progress status
                var newTracking = new TaskTimeTracking
                {
                    TodoTaskId = taskId,
                    StatusId = newStatusId,
                    StartTime = now,
                    Notes = notes,
                    CreatedAt = now
                };
                await _unitOfWork.TaskTimeTrackings.AddAsync(newTracking);
            }
            else if (newStatusId == 3) // Done
            {
                task.CompletedAt = now;
                task.IsComplete = true;
            }
            else if (newStatusId == 1) // To Do
            {
                task.StartedAt = null;
                task.CompletedAt = null;
                task.IsComplete = false;
            }

            task.StatusId = newStatusId;
            task.StatusChangedAt = now;
            task.UpdatedAt = now;

            await _unitOfWork.TodoTasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<TimeSpan> CalculateWorkTimeAsync(int taskId)
        {
            var trackings = await _context.TaskTimeTrackings
                .Where(t => t.TodoTaskId == taskId && t.StatusId == 2 && t.EndTime != null) // Completed In Progress trackings
                .ToListAsync();

            var totalTime = TimeSpan.Zero;
            foreach (var tracking in trackings)
            {
                totalTime += tracking.Duration ?? TimeSpan.Zero;
            }

            return totalTime;
        }

        public async Task<List<DailyWorkReport>> GetDailyWorkReportAsync(int userId, DateTime startDate, DateTime endDate)
        {
            var reports = new List<DailyWorkReport>();
            var currentDate = startDate.Date;

            while (currentDate <= endDate.Date)
            {
                var dayReport = new DailyWorkReport
                {
                    Date = currentDate,
                    TaskDetails = new List<TaskWorkDetail>()
                };

                // Get all completed time trackings that were active during this day
                var dayTrackings = await _context.TaskTimeTrackings
                    .Include(t => t.TodoTask)
                    .Include(t => t.Status)
                    .Where(t => t.TodoTask.UserId == userId &&
                               t.StatusId == 2 && // In Progress status
                               t.EndTime != null && // Only completed trackings
                               t.StartTime < currentDate.AddDays(1) &&
                               t.EndTime > currentDate)
                    .ToListAsync();

                var totalWorkTime = TimeSpan.Zero;
                var taskDetailsDict = new Dictionary<int, TaskWorkDetail>();

                foreach (var tracking in dayTrackings)
                {
                    // Use the stored duration for completed trackings
                    var workTime = tracking.Duration ?? TimeSpan.Zero;
                    totalWorkTime += workTime;

                    if (taskDetailsDict.ContainsKey(tracking.TodoTaskId))
                    {
                        taskDetailsDict[tracking.TodoTaskId].WorkTime += workTime;
                    }
                    else
                    {
                        taskDetailsDict[tracking.TodoTaskId] = new TaskWorkDetail
                        {
                            TaskId = tracking.TodoTaskId,
                            TaskTitle = tracking.TodoTask.Title,
                            WorkTime = workTime,
                            Status = tracking.Status.Name
                        };
                    }
                }

                // Get completed tasks for this day
                var completedTasks = await _context.TodoTasks
                    .Where(t => t.UserId == userId &&
                               t.CompletedAt.HasValue &&
                               t.CompletedAt.Value.Date == currentDate)
                    .CountAsync();

                dayReport.TotalWorkTime = totalWorkTime;
                dayReport.TasksCompleted = completedTasks;
                dayReport.TaskDetails = taskDetailsDict.Values.ToList();
                reports.Add(dayReport);

                currentDate = currentDate.AddDays(1);
            }

            return reports;
        }

        public async Task<List<HourlyWorkReport>> GetHourlyWorkReportAsync(int userId, DateTime date)
        {
            var reports = new List<HourlyWorkReport>();
            var dayStart = date.Date;
            var dayEnd = date.Date.AddDays(1);

            // Get all completed trackings for the day in one query
            var dayTrackings = await _context.TaskTimeTrackings
                .Include(t => t.TodoTask)
                .Where(t => t.TodoTask.UserId == userId &&
                           t.StatusId == 2 && // In Progress status
                           t.EndTime != null && // Only completed trackings
                           t.StartTime < dayEnd &&
                           t.EndTime > dayStart)
                .ToListAsync();

            for (int hour = 0; hour <= 23; hour++) // 24 hours (00:00 to 23:00)
            {
                var hourStart = date.Date.AddHours(hour);
                var hourEnd = hourStart.AddHours(1);

                var hourReport = new HourlyWorkReport
                {
                    Hour = hour,
                    TaskTitles = new List<string>()
                };

                var workTime = TimeSpan.Zero;
                var taskTitlesSet = new HashSet<string>();
                
                // Check which trackings overlap with this hour
                foreach (var tracking in dayTrackings)
                {
                    // Calculate the portion of work time that falls within this hour
                    var startTime = tracking.StartTime > hourStart ? tracking.StartTime : hourStart;
                    var endTime = tracking.EndTime!.Value < hourEnd ? tracking.EndTime.Value : hourEnd;

                    if (startTime < endTime)
                    {
                        var hourWorkTime = CalculateWorkTime(startTime, endTime);
                        workTime += hourWorkTime;
                        taskTitlesSet.Add(tracking.TodoTask.Title);
                    }
                }

                hourReport.WorkTime = workTime;
                hourReport.TaskTitles = taskTitlesSet.ToList();
                hourReport.TasksInProgress = taskTitlesSet.Count;
                reports.Add(hourReport);
            }

            return reports;
        }

        // New method for minute-level precision reporting
        public async Task<List<MinuteWorkReport>> GetMinuteWorkReportAsync(int userId, DateTime date)
        {
            var reports = new List<MinuteWorkReport>();
            var dayStart = date.Date; // Start of day (00:00)
            var dayEnd = date.Date.AddDays(1); // End of day (24:00)

            // Get all completed trackings for the day in one query
            var dayTrackings = await _context.TaskTimeTrackings
                .Include(t => t.TodoTask)
                .Where(t => t.TodoTask.UserId == userId &&
                           t.StatusId == 2 && // In Progress status
                           t.EndTime != null && // Only completed trackings
                           t.StartTime < dayEnd &&
                           t.EndTime > dayStart)
                .ToListAsync();

            // Create minute-by-minute reports
            for (int minute = 0; minute < 1440; minute++) // 24 hours * 60 minutes = 1440 minutes
            {
                var minuteStart = dayStart.AddMinutes(minute);
                var minuteEnd = minuteStart.AddMinutes(1);

                var minuteReport = new MinuteWorkReport
                {
                    Time = minuteStart,
                    Hour = minuteStart.Hour,
                    Minute = minuteStart.Minute,
                    TaskTitles = new List<string>(),
                    IsWorking = false
                };

                var taskTitlesSet = new HashSet<string>();
                
                // Check which trackings overlap with this minute
                foreach (var tracking in dayTrackings)
                {
                    var startTime = tracking.StartTime > minuteStart ? tracking.StartTime : minuteStart;
                    var endTime = tracking.EndTime ?? minuteEnd;
                    endTime = endTime < minuteEnd ? endTime : minuteEnd;

                    if (startTime < endTime)
                    {
                        minuteReport.IsWorking = true;
                        taskTitlesSet.Add(tracking.TodoTask.Title);
                    }
                }

                minuteReport.TaskTitles = taskTitlesSet.ToList();
                minuteReport.TasksInProgress = taskTitlesSet.Count;
                reports.Add(minuteReport);
            }

            return reports;
        }

        public async Task<List<MonthlyWorkReport>> GetMonthlyWorkReportAsync(int userId, int year)
        {
            var reports = new List<MonthlyWorkReport>();

            for (int month = 1; month <= 12; month++)
            {
                var monthStart = new DateTime(year, month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                // Get completed tasks for this month
                var completedTasks = await _context.TodoTasks
                    .Where(t => t.UserId == userId &&
                               t.CompletedAt.HasValue &&
                               t.CompletedAt.Value.Year == year &&
                               t.CompletedAt.Value.Month == month)
                    .CountAsync();

                // Get time trackings for this month - include all trackings that overlap with the month
                var monthTrackings = await _context.TaskTimeTrackings
                    .Include(t => t.TodoTask)
                    .Where(t => t.TodoTask.UserId == userId &&
                               t.StatusId == 2 && // In Progress status
                               t.EndTime != null && // Only completed trackings
                               t.StartTime < monthEnd.AddDays(1) &&
                               t.EndTime > monthStart)
                    .ToListAsync();

                var totalWorkTime = TimeSpan.Zero;
                foreach (var tracking in monthTrackings)
                {
                    // Only count time within the month
                    var effectiveStart = tracking.StartTime > monthStart ? tracking.StartTime : monthStart;
                    var effectiveEnd = tracking.EndTime!.Value < monthEnd.AddDays(1) ? tracking.EndTime.Value : monthEnd.AddDays(1);
                    
                    if (effectiveStart < effectiveEnd)
                    {
                        totalWorkTime += CalculateWorkTime(effectiveStart, effectiveEnd);
                    }
                }

                reports.Add(new MonthlyWorkReport
                {
                    Month = month,
                    TotalWorkTime = totalWorkTime,
                    TasksCompleted = completedTasks
                });
            }

            return reports;
        }

        public async Task<TimeSpan> GetTotalWorkTimeAsync(int userId, DateTime startDate, DateTime endDate)
        {
            var trackings = await _context.TaskTimeTrackings
                .Where(t => t.TodoTask.UserId == userId &&
                           t.StatusId == 2 && // In Progress status
                           t.EndTime != null && // Only completed trackings
                           t.StartTime < endDate &&
                           t.EndTime > startDate)
                .ToListAsync();

            var totalTime = TimeSpan.Zero;
            foreach (var tracking in trackings)
            {
                var effectiveStart = tracking.StartTime > startDate ? tracking.StartTime : startDate;
                var effectiveEnd = tracking.EndTime!.Value < endDate ? tracking.EndTime.Value : endDate;
                
                if (effectiveStart < effectiveEnd)
                {
                    totalTime += CalculateWorkTime(effectiveStart, effectiveEnd);
                }
            }

            return totalTime;
        }

        public async Task<List<TaskTimeTracking>> GetTaskTimeTrackingsAsync(int taskId)
        {
            return await _context.TaskTimeTrackings
                .Include(t => t.Status)
                .Where(t => t.TodoTaskId == taskId)
                .OrderBy(t => t.StartTime)
                .ToListAsync();
        }

        private TimeSpan CalculateWorkTime(DateTime startTime, DateTime endTime)
        {
            if (startTime >= endTime) return TimeSpan.Zero;

            // Calculate total time without working hours restriction (24/7)
            return endTime - startTime;
        }

        private DateTime Max(DateTime a, DateTime b) => a > b ? a : b;
        private DateTime Min(DateTime a, DateTime b) => a < b ? a : b;

        // Debug method to help troubleshoot time tracking
        public async Task<string> DebugTimeTrackingAsync(int taskId)
        {
            var trackings = await _context.TaskTimeTrackings
                .Where(t => t.TodoTaskId == taskId)
                .OrderBy(t => t.StartTime)
                .ToListAsync();

            var result = $"Task {taskId} Time Trackings:\n";
            foreach (var tracking in trackings)
            {
                result += $"  Status: {tracking.StatusId}, Start: {tracking.StartTime}, End: {tracking.EndTime}, Duration: {tracking.Duration}\n";
            }

            var task = await _unitOfWork.TodoTasks.GetByIdAsync(taskId);
            result += $"Task TotalWorkTime: {task?.TotalWorkTime}\n";
            result += $"Task StartedAt: {task?.StartedAt}\n";
            result += $"Task CompletedAt: {task?.CompletedAt}\n";

            return result;
        }

        // Debug method to check all trackings for a user
        public async Task<object> DebugUserTrackingsAsync(int userId)
        {
            var trackings = await _context.TaskTimeTrackings
                .Include(t => t.TodoTask)
                .Include(t => t.Status)
                .Where(t => t.TodoTask.UserId == userId)
                .OrderBy(t => t.StartTime)
                .ToListAsync();

            return new
            {
                userId = userId,
                totalTrackings = trackings.Count,
                trackings = trackings.Select(t => new
                {
                    taskId = t.TodoTaskId,
                    taskTitle = t.TodoTask.Title,
                    statusId = t.StatusId,
                    statusName = t.Status?.Name,
                    startTime = t.StartTime,
                    endTime = t.EndTime,
                    duration = t.Duration?.TotalMinutes ?? 0,
                    durationFormatted = t.Duration?.ToString(@"hh\:mm") ?? "00:00",
                    isCompleted = t.EndTime != null
                }).ToList()
            };
        }
    }
}

