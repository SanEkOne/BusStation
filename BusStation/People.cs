using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStation
{
    public class People
    {
        public int AmountOfPeople = 30;
        public Random random = new Random();
        object locker = new object();

        public void NewPeople()
        {
            lock (locker)
            {
                int amount = random.Next(5, 20);
                AmountOfPeople += amount;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Arived {amount} new people. Amount of people: {AmountOfPeople}");
                Console.ResetColor();
                Console.WriteLine();
            }
        }
        public void RemovePeople(int amount)
        {
            lock (locker)
            {
                if (AmountOfPeople >= amount)
                {
                    AmountOfPeople -= amount;
                }
                else
                {
                    AmountOfPeople = 0;
                }
            }
        }
    }
}
