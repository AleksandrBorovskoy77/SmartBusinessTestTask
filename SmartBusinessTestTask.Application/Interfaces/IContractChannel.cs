using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Application.Interfaces
{
    public interface IContractChannel
    {
        public void Enqueue(string message);
        public ValueTask<string> DequeueAsync(CancellationToken token);
    }
}
