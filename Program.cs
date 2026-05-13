namespace smartParking2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Park park = new Park();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Park     [1]");
                Console.WriteLine("Vacate   [2]");
                Console.WriteLine("Optimize  [3]");
                Console.WriteLine("Exit     [4]");
                var choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("Inserisci il numero della colonna in cui vuoi parcheggiare (1-10):");
                    var n = Console.ReadLine();

                    park.Parking(int.Parse(n));
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Inserisci il numero della colonna da cui vuoi uscire (1-10):");
                    var column = Console.ReadLine();
                    Console.WriteLine("Inserisci il numero del piano da cui vuoi uscire (1-24):");
                    var pianoNumber = Console.ReadLine();
                    Console.WriteLine("Inserisci il nome della cella da cui vuoi uscire (SUD/NORD):");
                    var cellName = Console.ReadLine();
                    Console.WriteLine("Inserisci il nome della box da cui vuoi uscire (EST/OVEST):");
                    var boxName = Console.ReadLine();
                    park.VacateParking(int.Parse(column), int.Parse(pianoNumber), cellName, boxName);
                    Console.ReadKey();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Ottimizzazione in corso...");
                    park.OptimizePark();
                    Console.WriteLine("Ottimizzazione completata.");
                    Console.ReadKey();
                }
                else if (choice == "4")
                {
                    break;
                }
            }
        }
    }
}
