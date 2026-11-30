using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    internal class LecturerNotes :CourseMaterial
    {
        public string moduleName;
        public string title;
        public LecturerNotes(string title, string moduleName)
            : base(title, moduleName) 
        {
            
                
        }

        public override string GetReminder()
        {
            return $"Notes for {moduleName} are available: {title}";
        }
    }
}
