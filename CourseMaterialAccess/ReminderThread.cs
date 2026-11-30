using System;
using System.Threading;

namespace CourseMaterialAccess
{
    internal class ReminderThread
    {
        private readonly MaterialManager manager;
        private Thread thread;

        public ReminderThread(MaterialManager manager)
        {
            this.manager = manager;
        }

        public void Start()
        {
            thread = new Thread(new ThreadStart(Run));
            thread.IsBackground = true;
            thread.Start();
        }

        private void Run()
        {
            while (true)
            {
                try
                {
                    manager.CheckDueMaterials();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Reminder error: " + ex.Message);
                }

                Thread.Sleep(60000); // check every 60 seconds
            }
        }
    }
}
