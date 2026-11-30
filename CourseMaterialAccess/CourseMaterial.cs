using System;

namespace CourseMaterialAccess
{
    internal abstract class CourseMaterial
    {
        public int Id { get; protected set; }
        public string ModuleName { get; protected set; }
        public string Title { get; protected set; }
        public int Semester { get; protected set; }

        /// "Assignment", "Textbook", or "LecturerNotes"
        public string MaterialType { get; protected set; }

        /// Due date (for assignments) or availability/study date (for textbook/notes).
        public DateTime RelatedDate { get; protected set; }

        protected CourseMaterial(int id, string moduleName, string title, int semester, string materialType, DateTime relatedDate)
        {
            Id = id;
            ModuleName = moduleName;
            Title = title;
            Semester = semester;
            MaterialType = materialType;
            RelatedDate = relatedDate;
        }

        public void ShowDetails()
        {
            Console.WriteLine($"[{MaterialType}] {ModuleName} | {Title} | Semester {Semester} | Date: {RelatedDate:yyyy-MM-dd HH:mm}");
        }

        public abstract string GetReminder();
    }
}
