using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            foreach (var m in materials)
            {
                if (m.ModuleName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    m.MaterialType.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    m.ShowDetails();
                }
            }
        }

        public void ListByModule(string module)
        {
            foreach (var m in materials)
            {
                if (m.ModuleName.Equals(module, StringComparison.OrdinalIgnoreCase))
                {
                    m.ShowDetails();
                }
            }
        }

        public void ListAll()
        {
            foreach (var m in materials)
            {
                m.ShowDetails();
            }
        }

        public void CheckDueMaterials()
        {
            var today = DateTime.Now.Date; // today at midnight

            foreach (var m in materials)
            {
                if (m.RelatedDate.Date == today) // compare only the date part
                {
                    OnMaterialDue?.Invoke(m);
                }
            }
        }
    }
}

