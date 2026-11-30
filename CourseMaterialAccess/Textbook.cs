using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    internal class Textbook : CourseMaterial
    {

        public Textbook(string title,string moduleName) : base (title, moduleName) { }

        public override string GetReminder()
        {
            return $"Textbook for {ModuleName} is available : {title}";
        }
    }
}
