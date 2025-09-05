using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStation
{
    public class Bus
    {
        object locker = new object();

        public void Bus1Arrival(People people)
        {
            Thread.Sleep(2000);
            lock (locker)
            {
                people.RemovePeople(10);
                Console.WriteLine($"Bus 1 arrived!\n{people.AmountOfPeople} people on the station.");
                Console.WriteLine();
            }
        }
    }
}
