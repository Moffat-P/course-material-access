using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    internal abstract class CourseMaterial
    {
        int id;
        string moduleName;
        string title;
        int semester;
        string materialType; //e.g. Notes, Assignments, Textbook
        string filePath;
        DateTime relatedDate;
        bool reminderSet;

        public CourseMaterial(int id, string moduleName, string title, int semester, string materialType, string filePath, DateTime relatedDate)
        {
            this.id = id;
            this.moduleName = moduleName;
            this.title = title;
            this.semester = semester;
            this.materialType = materialType;
            this.filePath = filePath;
            this.relatedDate = relatedDate;
            reminderSet = false;
        }

        public CourseMaterial(string title, string moduleName)
        {
            this.title = title;
            this.moduleName = moduleName;
        }

        public int Id { get => id; set => id = value; }
        public string ModuleName { get => moduleName; set => moduleName = value; }
        
        public int Semester { get => semester; set => semester = value; }
        public string MaterialType { get => materialType; set => materialType = value; }
        public string FilePath { get => filePath; set => filePath = value; }
        public DateTime RelatedDate { get => relatedDate; set => relatedDate = value; }

        public void ShowDetails()
        {
            Console.WriteLine($"{moduleName} - {materialType} ({filePath})");
        }
        public abstract string GetReminder();
    }
}
