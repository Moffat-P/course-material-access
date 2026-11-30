using System;
using System.Collections.Generic;
using static CourseMaterialAccess.Program;

namespace CourseMaterialAccess
{
    internal class MaterialManager
    {
        private readonly List<CourseMaterial> materials = new List<CourseMaterial>();

        public event MaterialDueHandler OnMaterialDue;

        public void AddMaterial(CourseMaterial material)
        {
            materials.Add(material);
        }

        public void SearchMaterial(string keyword)
        {
            bool any = false;
            foreach (var m in materials)
            {
                if (m.ModuleName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    m.MaterialType.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    m.Title.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    m.ShowDetails();
                    any = true;
                }
            }

            if (!any)
            {
                Console.WriteLine("No materials matched your search.");
            }
        }

        public void ListByModule(string module)
        {
            bool any = false;
            foreach (var m in materials)
            {
                if (m.ModuleName.Equals(module, StringComparison.OrdinalIgnoreCase))
                {
                    m.ShowDetails();
                    any = true;
                }
            }

            if (!any)
            {
                Console.WriteLine("No materials found for that module.");
            }
        }

        public void ListAll()
        {
            if (materials.Count == 0)
            {
                Console.WriteLine("No materials available.");
                return;
            }

            foreach (var m in materials)
            {
                m.ShowDetails();
            }
        }

        /// <summary>
        /// Triggers reminders:
        /// - Assignment: due today OR exactly 3 days from today
        /// - Textbook/LecturerNotes: available today (by date)
        /// </summary>
        public void CheckDueMaterials()
        {
            var today = DateTime.Now.Date;
            var in3Days = today.AddDays(3);

            foreach (var m in materials)
            {
                if (m.MaterialType == "Assignment")
                {
                    var d = m.RelatedDate.Date;
                    if (d == today || d == in3Days)
                    {
                        OnMaterialDue?.Invoke(m);
                    }
                }
                else if (m.MaterialType == "Textbook" || m.MaterialType == "LecturerNotes")
                {
                    if (m.RelatedDate.Date == today)
                    {
                        OnMaterialDue?.Invoke(m);
                    }
                }
            }
        }
    }
}
