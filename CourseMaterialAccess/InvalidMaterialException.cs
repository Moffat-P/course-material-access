using System;

namespace CourseMaterialAccess
{
    internal class InvalidMaterialException : Exception
    {
        public InvalidMaterialException(string message) : base(message) { }
    }
}
