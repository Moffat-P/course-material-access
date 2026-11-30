using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    internal interface IReminderService
    {
          void SendReminder(CourseMaterial material)
        {
            Console.WriteLine(material.GetReminder());
        }
    }
}
