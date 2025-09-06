using TodoApp.Data.Entities;
using TodoApp.Data.Repositories;
using TaskStatusEntity = TodoApp.Data.Entities.TaskStatus;

namespace TodoApp.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Role> Roles { get; }
        IRepository<UserRole> UserRoles { get; }
        IRepository<TodoTask> TodoTasks { get; }
        IRepository<TodoTaskCategory> TodoTaskCategories { get; }
        IRepository<TaskStatusEntity> TaskStatuses { get; }
        IRepository<TaskTimeTracking> TaskTimeTrackings { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
