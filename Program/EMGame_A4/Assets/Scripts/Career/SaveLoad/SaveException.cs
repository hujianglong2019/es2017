using System;
namespace Career.SaveLoad
{
    internal class SaveException : Exception
    {
        public SaveException()
        {
        }

        public SaveException(string message) : base(message)
        {
        }

        public SaveException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}

