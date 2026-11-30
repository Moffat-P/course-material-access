using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    internal class Assignment:CourseMaterial
    {
        public string title;
        public DateTime DueDate {  get; set; }
        public Assignment (string title,string moduleName, DateTime DueDate)
            : base(title, moduleName)
        {
            DueDate = DueDate;
        }
        public override string GetReminder()
        {
            return $"Reminder : {title} for {ModuleName} is due on {DueDate:yyyy-MM-dd HH:mm}";
        }
    }
}
