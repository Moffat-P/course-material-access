using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    internal class ConsoleReminder : IReminderService
    {
        public void SendReminder(CourseMaterial material)
        {
            Console.WriteLine($"REMINDER: {material.MaterialType} for {material.ModuleName} is due on {material.RelatedDate.Year}-{material.RelatedDate.Month}-{material.RelatedDate.Day} at {material.RelatedDate.Hour}:{material.RelatedDate.Minute}");
        }
    }
}
