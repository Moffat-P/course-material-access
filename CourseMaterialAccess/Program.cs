using System;
using System.Collections.Generic;
using System.Globalization;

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
        // Custom delegate for .NET Framework compatibility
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
                Console.WriteLine("\n===== COURSE MATERIAL MANAGER =====");
                foreach (MaterialMenu option in Enum.GetValues(typeof(MaterialMenu)))
                {
                    Console.WriteLine($"{(int)option}. {option}");
                }
                Console.Write("Choice: ");

                if (!int.TryParse(Console.ReadLine(), out int input) ||
                    input < (int)MaterialMenu.AddMaterial ||
                    input > (int)MaterialMenu.Exit)
                {
                    Console.WriteLine("Invalid option. Try again.");
                    continue;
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
                            {
                                string key = (Console.ReadLine() ?? string.Empty).Trim();
                                manager.SearchMaterial(key);
                                manager.CheckDueMaterials();
                            }
                            break;

                        case MaterialMenu.ListByModule:
                            Console.Write("Enter module name: ");
                            {
                                string mod = (Console.ReadLine() ?? string.Empty).Trim();
                                manager.ListByModule(mod);
                                manager.CheckDueMaterials();
                            }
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
            int id = ReadInt("Enter ID: ");

            Console.Write("Enter Module Name: ");
            string module = (Console.ReadLine() ?? string.Empty).Trim();

            int sem = ReadInt("Enter Semester (1 or 2): ", min: 1, max: 2);

            Console.WriteLine("Select Material Type: 1=Assignment, 2=Textbook, 3=LecturerNotes");
            int t = ReadInt("Type: ", min: 1, max: 3);

            Console.Write("Enter Title: ");
            string title = (Console.ReadLine() ?? string.Empty).Trim();

            // For all materials we capture a relevant date (due date or availability/study date)
            DateTime date = ReadDateTime("Enter Date (yyyy-MM-dd HH:mm): ", "yyyy-MM-dd HH:mm");

            if (string.IsNullOrWhiteSpace(module))
                throw new InvalidMaterialException("Module name cannot be empty.");

            CourseMaterial newMat;
            switch (t)
            {
                case 1: // Assignment
                    newMat = new Assignment(id, module, title, sem, date);
                    break;

                case 2: // Textbook
                    newMat = new Textbook(id, module, title, sem, date);
                    break;

                case 3: // LecturerNotes
                    newMat = new LecturerNotes(id, module, title, sem, date);
                    break;

                default:
                    throw new InvalidMaterialException("Unknown material type.");
            }

            manager.AddMaterial(newMat);
            Console.WriteLine("Material added successfully.");
        }

        private static int ReadInt(string prompt, int? min = null, int? max = null)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out int val))
                {
                    if (min.HasValue && val < min.Value)
                    {
                        Console.WriteLine($"Value must be >= {min.Value}.");
                        continue;
                    }
                    if (max.HasValue && val > max.Value)
                    {
                        Console.WriteLine($"Value must be <= {max.Value}.");
                        continue;
                    }
                    return val;
                }
                Console.WriteLine("Invalid number. Try again.");
            }
        }

        private static DateTime ReadDateTime(string prompt, string format)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (DateTime.TryParseExact(s, format, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime dt))
                {
                    return dt;
                }
                Console.WriteLine($"Invalid date/time. Expected format: {format}");
            }
        }
    }
}
