using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace FileIngestionService;

public class HealthCheckFunction(ILogger<HealthCheckFunction> logger, HealthCheckService healthCheckService)
{
    [Function(nameof(HealthCheckFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health")] HttpRequest req)
    {
        var report = await healthCheckService.CheckHealthAsync();

        logger.LogInformation("Health check called. Status: {status}", report.Status);

        return report.Status == HealthStatus.Healthy
            ? new OkObjectResult(new
            {
                status = "Healthy",
                checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString() })
            })
            : new ObjectResult(new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString(), error = e.Value.Exception?.Message })
            })
            { StatusCode = StatusCodes.Status503ServiceUnavailable };
    }
}
