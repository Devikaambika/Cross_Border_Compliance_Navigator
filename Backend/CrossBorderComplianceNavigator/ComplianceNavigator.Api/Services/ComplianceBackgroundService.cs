using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging; // Add pannunga
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ComplianceNavigator.Api.Data;

namespace ComplianceNavigator.Api.Services
{
    public class ComplianceBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ComplianceBackgroundService> _logger;

        public ComplianceBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ComplianceBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Compliance Service starting...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ComplianceDbContext>();
                        var service = scope.ServiceProvider.GetRequiredService<ComplianceService>();

                        // Unchecked actions-ah fetch panrom
                        var actions = context.BusinessActions
                            .Where(a => !a.IsChecked)
                            .ToList();

                        if (actions.Any())
                        {
                            foreach (var action in actions)
                            {
                                var result = service.CheckCompliance(action);

                                action.IsChecked = true;
                                action.IsCompliant = result.IsCompliant;

                                if (!result.IsCompliant)
                                {
                                    _logger.LogWarning($"🚨 VIOLATION: {action.ActionName}");
                                }
                            }

                            await context.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"{actions.Count} actions processed successfully.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing compliance.");
                }

                // 5 seconds wait pannum
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}