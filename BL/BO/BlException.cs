using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class BlException:Exception
    {
        public BlException(string message, Exception? innerException = null)
    : base(message, innerException) { }
    }
    public class BlInvalidDataException : BlException
    {
        public BlInvalidDataException(string message, Exception? innerException = null)
            : base(message, innerException) { }
    }
}
