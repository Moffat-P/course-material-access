using System;

namespace CourseMaterialAccess
{
    internal class Textbook : CourseMaterial
    {
        public Textbook(int id, string moduleName, string title, int semester, DateTime availableDate)
            : base(id, moduleName, title, semester, "Textbook", availableDate)
        {
        }

        public override string GetReminder()
        {
            return $"Textbook available for Module {ModuleName}.";
        }
    }
}
