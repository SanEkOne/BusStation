using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStation
{
    public class Station
    {
        public void WaitForBus(People people)
        {
            Bus bus = new Bus();

            Thread[] BusThreads = new Thread[2];
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Work day has been started!");
            Console.ResetColor();
            for (int hour = 1; hour <= 8; hour++)
            {
                Thread.Sleep(1000);
                people.NewPeople();
                BusThreads[0] = new Thread(() => bus.Bus1Arrival(people));
                BusThreads[1] = new Thread(() => bus.Bus1Arrival(people));

                foreach (var thread in BusThreads)
                {
                    thread.Start();
                }

                foreach (var thread in BusThreads)
                {
                    thread.Join();
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Work day has been finished!");
            Console.ResetColor();
        }
    }
}
