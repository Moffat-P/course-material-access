using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseMaterialAccess
{
    enum MaterialMenu
    {
        AddMaterial = 1,
        SearchMaterial,
        ListByModule,
        ListAll,
        Exit
    }
    internal class Program
    {
        public delegate void MaterialDueHandler(CourseMaterial material);
        static void Main(string[] args)
        {
            var manager = new MaterialManager();
            var reminder = new ConsoleReminder();
            manager.OnMaterialDue += reminder.SendReminder;

            var reminderThread = new ReminderThread(manager);
            reminderThread.Start();

            bool running = true;
            while (running)
            {
                foreach (MaterialMenu option in Enum.GetValues(typeof(MaterialMenu)))
                {
                    Console.WriteLine($"{(int)option}. {option}");
                }
                Console.Write("Choice: ");

                int input = int.Parse(Console.ReadLine());

                if (input > 5 || input < 1)
                {
                    Console.WriteLine("Invalid option. Try again");
                }

                MaterialMenu choice = (MaterialMenu)input;

                try
                {
                    switch (choice)
                    {
                        case MaterialMenu.AddMaterial:
                            AddMaterial(manager);
                            break;
                        case MaterialMenu.SearchMaterial:
                            Console.Write("Enter keyword: ");
                            string key = Console.ReadLine();
                            manager.SearchMaterial(key);
                            manager.CheckDueMaterials();
                            break;
                        case MaterialMenu.ListByModule:
                            Console.Write("Enter module name: ");
                            string mod = Console.ReadLine();
                            manager.ListByModule(mod);
                            manager.CheckDueMaterials();
                            break;
                        case MaterialMenu.ListAll:
                            manager.ListAll();
                            manager.CheckDueMaterials();
                            break;
                        case MaterialMenu.Exit:
                            Console.WriteLine("Closing Program....");
                            running = false;
                            break;
                    }

                } 
                catch (InvalidMaterialException e)
                {
                    Console.WriteLine($"Error: {e.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                }
            }

        }

        private static void AddMaterial(MaterialManager manager)
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Module Name: ");
            string module = Console.ReadLine();

            Console.Write("Enter Semester: ");
            int sem = int.Parse(Console.ReadLine());

            Console.Write("Enter Material Type: ");
            string type = Console.ReadLine();

            Console.Write("Enter File Path: ");
            string path = Console.ReadLine();

            Console.Write("Enter Related Date (yyyy-MM-dd HH:mm): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            if (string.IsNullOrWhiteSpace(module) || sem < 1 || sem > 2)
                throw new InvalidMaterialException("Invalid material info");

            var newMat = new CourseMaterial(id, module, sem, type, path, date);
            manager.AddMaterial(newMat);
            var materials = new List<CourseMaterial>
            {
                new Assignment("OOP Project", "PRG281", DateTime.Now.AddDays(3)),
                new Textbook("Data Structures PDF", "DBD281"),
                new LectureNote("Week 5 Lecture", "WPR181")
            };


            Console.ReadLine();
        }
    }
}
