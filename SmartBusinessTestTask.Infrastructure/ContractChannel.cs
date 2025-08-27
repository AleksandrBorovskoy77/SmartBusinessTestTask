using SmartBusinessTestTask.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure
{
    public class ContractChannel : IContractChannel
    {
        private readonly Channel<string> _channel = Channel.CreateUnbounded<string>();

        public void Enqueue(string message)
        {
            _channel.Writer.TryWrite(message);
        }
        public async ValueTask<string> DequeueAsync(CancellationToken token)
        {
            return await _channel.Reader.ReadAsync(token);
        }
    }
}
