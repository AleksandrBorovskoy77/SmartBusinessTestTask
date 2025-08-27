using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Domain.Exceptions
{
    public class AvailableAreaExceededException : Exception
    {
        public AvailableAreaExceededException(string message) : base(message)
        {
            
        }
    }
}
