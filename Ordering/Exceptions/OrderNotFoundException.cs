using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ordering.Exceptions
{
    public class OrderNotFoundException(string Name, object Key) : ApplicationException($"Entity {Name} - {Key} not found")
    {
    }
}