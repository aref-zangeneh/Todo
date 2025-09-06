using Microsoft.EntityFrameworkCore.Storage;
using TodoApp.Data.Context;
using TodoApp.Data.Entities;
using TodoApp.Data.Repositories;
using TaskStatusEntity = TodoApp.Data.Entities.TaskStatus;

namespace TodoApp.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TodoAppDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(TodoAppDbContext context)
        {
            _context = context;
            Users = new Repository<User>(_context);
            Roles = new Repository<Role>(_context);
            UserRoles = new Repository<UserRole>(_context);
            TodoTasks = new Repository<TodoTask>(_context);
            TodoTaskCategories = new Repository<TodoTaskCategory>(_context);
            TaskStatuses = new Repository<TaskStatusEntity>(_context);
            TaskTimeTrackings = new Repository<TaskTimeTracking>(_context);
        }

        public IRepository<User> Users { get; private set; }
        public IRepository<Role> Roles { get; private set; }
        public IRepository<UserRole> UserRoles { get; private set; }
        public IRepository<TodoTask> TodoTasks { get; private set; }
        public IRepository<TodoTaskCategory> TodoTaskCategories { get; private set; }
        public IRepository<TaskStatusEntity> TaskStatuses { get; private set; }
        public IRepository<TaskTimeTracking> TaskTimeTrackings { get; private set; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
