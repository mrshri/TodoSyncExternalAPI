using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoSyncExternalAPI.Application.Interface;
using TodoSyncExternalAPI.Domain.DTO;
using TodoSyncExternalAPI.Domain.Models;
using TodoSyncExternalAPI.Infrastructure.DATA;

namespace TodoSyncExternalAPI.Infrastructure.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TodoRepository> _logger;

        public TodoRepository(AppDbContext context, ILogger<TodoRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task UpsertTodosAsync(IEnumerable<Todo> todos, CancellationToken cancellationToken = default)
        {
            // ExecutionStrategy handles transient SQL Server failures (connection drops, timeouts)
            var strategy = _context.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    foreach (var todo in todos)
                    {
                        var existing = await _context.Todos
                            .FirstOrDefaultAsync(t => t.Id == todo.Id, cancellationToken);

                        if (existing is null)
                        {
                            await _context.Todos.AddAsync(todo, cancellationToken);
                        }
                        else
                        {
                            // Update fields (never overwrite PK)
                            existing.Title = todo.Title;
                            existing.IsCompleted = todo.IsCompleted;
                            existing.SyncedAt = todo.SyncedAt;
                            existing.IsActive = todo.IsActive;
                            _context.Todos.Update(existing);
                        }
                    }

                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    _logger.LogInformation("Transaction committed. Upserted {Count} records.", todos.Count());
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogError(ex, "Transaction rolled back during UpsertTodosAsync");
                    throw;
                }
            });
        }

        public async Task<IEnumerable<Todo>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _context.Todos.AsNoTracking().ToListAsync(cancellationToken);

    }
}
