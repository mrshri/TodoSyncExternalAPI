using TodoSyncExternalAPI.Domain.Models;

namespace TodoSyncExternalAPI.Application.Interface
{
    public interface ITodoRepository
    {
        Task UpsertTodosAsync(IEnumerable<Todo> todos, CancellationToken cancellationToken = default);
        Task<IEnumerable<Todo>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
