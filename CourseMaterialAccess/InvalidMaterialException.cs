using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    internal class InvalidMaterialException : Exception
    {
        public InvalidMaterialException(string message) : base(message) { }
    }
}
