using System;

namespace Core.Exceptions
{
    public class RecordNotFoundException : Exception
    {
        public RecordNotFoundException() : base("The requested record could not be found.")
        {
        }

        public RecordNotFoundException(string message) : base(message)
        {
        }
    }
}
