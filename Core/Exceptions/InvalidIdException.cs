using System;

namespace Core.Exceptions
{
    public class InvalidIdException : Exception
    {
        public InvalidIdException() : base("The provided ID is invalid.")
        {
        }

        public InvalidIdException(string message) : base(message)
        {
        }
    }
}
