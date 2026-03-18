using System;

namespace Core.Exceptions
{
    public class DuplicateRecordException : Exception
    {
        public DuplicateRecordException() : base("A record with the same unique identifier already exists.")
        {
        }

        public DuplicateRecordException(string message) : base(message)
        {
        }
    }
}
