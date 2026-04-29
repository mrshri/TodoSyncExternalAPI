using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoSyncExternalAPI.Application.Services;

namespace TodoSyncExternalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly TodoSyncService _syncService;
        private readonly ILogger<TodoController> _logger;

        public TodoController(TodoSyncService syncService, ILogger<TodoController> logger)
        {
            _syncService = syncService;
            _logger = logger;
        }

        /// <summary>
        /// Fetches todos from external API and syncs them to the database.
        /// </summary>
        [HttpPost("sync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        public async Task<IActionResult> SyncTodos(CancellationToken cancellationToken)
        {
            _logger.LogInformation("POST /api/todo/sync called");
            var syncedCount = await _syncService.FetchTodosAsync(cancellationToken);
            return Ok(new { Message = "Sync successful", SyncedCount = syncedCount });
        }

        /// <summary>
        /// Returns all synced todos from the database.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var todos = await _syncService.GetSyncedTodosAsync(cancellationToken);
            return Ok(todos);
        }
    }
}
