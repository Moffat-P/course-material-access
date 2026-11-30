using System;

namespace CourseMaterialAccess
{
    internal class LecturerNotes : CourseMaterial
    {
        public LecturerNotes(int id, string moduleName, string title, int semester, DateTime availableDate)
            : base(id, moduleName, title, semester, "LecturerNotes", availableDate)
        {
        }

        public override string GetReminder()
        {
            // Requirement: "Notes available for Module {ModuleName}"
            return $"Notes available for Module {ModuleName}.";
        }
    }
}
