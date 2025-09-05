using System.Threading;

namespace BusStation
{
    public class Program
    {
        static void Main(string[] args)
        {
            People people = new People();
            Station station = new Station();
            station.WaitForBus(people);
        }
    }
}
