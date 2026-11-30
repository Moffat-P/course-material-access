using System;

namespace CourseMaterialAccess
{
    internal class ConsoleReminder : IReminderService
    {
        public void SendReminder(CourseMaterial material)
        {
            // Specific phrasing per requirement
            if (material.MaterialType == "Assignment")
            {
                Console.WriteLine($"REMINDER: Assignment for {material.ModuleName} is due on {material.RelatedDate:yyyy-MM-dd} at {material.RelatedDate:HH:mm}");
                return;
            }

            if (material.MaterialType == "Textbook")
            {
                Console.WriteLine($"INFO: Textbook available for Module {material.ModuleName}.");
                return;
            }

            if (material.MaterialType == "LecturerNotes")
            {
                Console.WriteLine($"INFO: Notes available for Module {material.ModuleName}.");
                return;
            }

            // Fallback
            Console.WriteLine(material.GetReminder());
        }
    }
}
