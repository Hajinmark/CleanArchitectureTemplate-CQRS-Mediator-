using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Exceptions
{
    public class EmailAlreadyExistsException: InvalidOperationException
    {
        public EmailAlreadyExistsException(string message) : base(message){ }
        public EmailAlreadyExistsException(string message, Exception innerException) : base(message, innerException) { }
    }
}
