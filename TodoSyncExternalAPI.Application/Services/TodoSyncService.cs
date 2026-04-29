using Microsoft.Extensions.Logging;
using TodoSyncExternalAPI.Application.Interface;
using TodoSyncExternalAPI.Domain.DTO;
using TodoSyncExternalAPI.Domain.Models;

namespace TodoSyncExternalAPI.Application.Services
{
    public class TodoSyncService : IExternalTodoService
    {
        private readonly IExternalTodoService _externalTodoService;
        private readonly ITodoRepository _todoRepository;
        private readonly ILogger<TodoSyncService> _logger;

        public TodoSyncService(
            IExternalTodoService externalTodoService,
            ITodoRepository todoRepository,
            ILogger<TodoSyncService> logger)
        {
            _externalTodoService = externalTodoService;
            _todoRepository = todoRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ExternalTodoDto>> FetchTodosAsync(CancellationToken cancellationToken = default)
        {

            _logger.LogInformation("TodoSyncService: Starting sync at {Time}", DateTime.UtcNow);

            // 1. Fetch from external API
            var externalTodos = (await _externalTodoService.FetchTodosAsync(cancellationToken)).ToList();
            _logger.LogInformation("Fetched {Count} todos from external API", externalTodos.Count);

            // 2. Map external DTOs → internal entities
            var todos = externalTodos.Select(dto => new Todo
            {
                Id = dto.Id,
                UserId = dto.UserId,
                Title = dto.Title,
                IsCompleted = dto.Completed,
                SyncedAt = DateTime.UtcNow,
                IsActive = true
            }).ToList();

            // 3. Persist
            await _todoRepository.UpsertTodosAsync(todos, cancellationToken);
            _logger.LogInformation("Upserted {Count} todos into database", todos.Count);

            return externalTodos;
        }

        public async Task<IEnumerable<Todo>> GetSyncedTodosAsync(CancellationToken cancellationToken = default)
            => await _todoRepository.GetAllAsync(cancellationToken);
    }
}
