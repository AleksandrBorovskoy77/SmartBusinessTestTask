using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SmartBusinessTestTask.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure
{
    public class ContractBackgroundService : BackgroundService
    {
        private readonly IContractChannel _channel;
        private readonly ILogger<ContractBackgroundService> _logger;

        public ContractBackgroundService(IContractChannel channel, ILogger<ContractBackgroundService> logger)
        {
            _channel = channel;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var message = await _channel.DequeueAsync(stoppingToken);
                _logger.Log(LogLevel.Information, message);
            }
        }
    }
}
