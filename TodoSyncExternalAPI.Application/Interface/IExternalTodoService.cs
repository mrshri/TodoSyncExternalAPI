using TodoSyncExternalAPI.Domain.DTO;

namespace TodoSyncExternalAPI.Application.Interface
{
    public interface IExternalTodoService
    {
        Task<IEnumerable<ExternalTodoDto>> FetchTodosAsync(CancellationToken cancellationToken = default);
    }

}

