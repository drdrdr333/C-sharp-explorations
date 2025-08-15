using System;

namespace Lab2
{
    public class InvalidListCountException : Exception
    {
        public InvalidListCountException() : base("Invalid count within the list.") { }

        public InvalidListCountException(string message) : base(message) { }

        public InvalidListCountException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
