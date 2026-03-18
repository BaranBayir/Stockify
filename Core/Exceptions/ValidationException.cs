using System;

namespace Core.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException() : base("A validation error occurred.")
        {
        }

        public ValidationException(string message) : base(message)
        {
        }
    }
}
