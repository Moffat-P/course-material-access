using System;

namespace CourseMaterialAccess
{
    internal class Assignment : CourseMaterial
    {
        public DateTime DueDate => RelatedDate;

        public Assignment(int id, string moduleName, string title, int semester, DateTime dueDate)
            : base(id, moduleName, title, semester, "Assignment", dueDate)
        {
        }

        public override string GetReminder()
        {
            return $"Assignment for {ModuleName} is due on {DueDate:yyyy-MM-dd} at {DueDate:HH:mm}";
        }
    }
}
