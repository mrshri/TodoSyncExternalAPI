using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using TodoSyncExternalAPI.Application.Interface;
using TodoSyncExternalAPI.Domain.DTO;

namespace TodoSyncExternalAPI.Infrastructure.Repositories
{
    public class ExternalTodoService : IExternalTodoService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ExternalTodoService> _logger;

        private const string TodosEndpoint = "todos";

        public ExternalTodoService(HttpClient httpClient, ILogger<ExternalTodoService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IEnumerable<ExternalTodoDto>> FetchTodosAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Calling external API: {BaseAddress}{Endpoint}",
                _httpClient.BaseAddress, TodosEndpoint);

            var response = await _httpClient.GetAsync(TodosEndpoint, cancellationToken);
            response.EnsureSuccessStatusCode();  // throws HttpRequestException on 4xx/5xx

            var todos = await response.Content.ReadFromJsonAsync<IEnumerable<ExternalTodoDto>>(
                cancellationToken: cancellationToken);

            return todos ?? Enumerable.Empty<ExternalTodoDto>();
        }
    }
}
