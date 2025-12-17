using System;

namespace Black_jack
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Välkommen till Svarta Jack!");
                int val = 0;
                int vinsterspelare = 0;
                int vinsterdator = 0;
                Random rnd = new Random();

                while (val != 4)
                {
                    Console.WriteLine("\nVälj ett alternativ:");
                    Console.WriteLine("1. Spela Black Jack");
                    Console.WriteLine("2. Visa regler");
                    Console.WriteLine("3. Visa senaste vinare");
                    Console.WriteLine("4. Avsluta");
                    val = int.Parse(Console.ReadLine());

                    switch (val)
                    {
                        case 1:
                            Console.WriteLine("Nu kommer två kort dras av per spelare");
                            int spelaren = 0;
                            int datorn = 0;

                            int x = rnd.Next(1, 12);
                            int y = rnd.Next(1, 12);
                            int x2 = rnd.Next(1, 12);
                            int y2 = rnd.Next(1, 12);

                            spelaren = x + y;
                            datorn = x2 + y2;

                            Console.WriteLine($"Din poäng: {spelaren}");
                            Console.WriteLine($"Datorns synliga kort: {x2}");

                            Console.WriteLine("Vill du dra ett kort till? (j/n)");
                            string svar = Console.ReadLine().ToLower();
                            int z = 0;
                            int u = 0;

                            while (svar == "j" && spelaren <= 21)
                            {
                                z = rnd.Next(1, 12);
                                spelaren += z;
                                Console.WriteLine($"Du drog {z}, totalt: {spelaren}");

                                if (spelaren > 21)
                                {
                                    if (x == 11) { spelaren -= 10; x = 1; }
                                    else if (y == 11) { spelaren -= 10; y = 1; }
                                    else if (z == 11) { spelaren -= 10; z = 1; }
                                }

                                if (spelaren > 21)
                                {
                                    Console.WriteLine("Du har över 21 poäng och du förlorar!");
                                    vinsterdator++;
                                    break;
                                }

                                Console.WriteLine("Vill du dra ett kort till? (j/n)");
                                svar = Console.ReadLine().ToLower();
                            }

                           
                            while (svar == "n" && datorn <= 21 && spelaren <= 21)
                            {
                                if (datorn < 17)
                                {
                                    u = rnd.Next(1, 12);
                                    datorn += u;
                                    Console.WriteLine($"Datorn drog {u}, totalt: {datorn}");

                                    if (datorn > 21)
                                    {
                                        if (x2 == 11) { datorn -= 10; x2 = 1; }
                                        else if (y2 == 11) { datorn -= 10; y2 = 1; }
                                        else if (u == 11) { datorn -= 10; u = 1; }
                                    }
                                }

                                if (datorn > 21)
                                {
                                    Console.WriteLine("Datorn har över 21 poäng och du vinner!");
                                    vinsterspelare++;
                                    break;
                                }

                                if (datorn >= 17)
                                {
                                    Console.WriteLine($"Slutpoäng - Du: {spelaren}, Dator: {datorn}");
                                    if (spelaren > datorn)
                                    {
                                        Console.WriteLine("Du vinner!");
                                        vinsterspelare++;
                                    }
                                    else if (datorn > spelaren)
                                    {
                                        Console.WriteLine("Datorn vinner!");
                                        vinsterdator++;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Oavgjort!");
                                    }
                                    break;
                                }
                            }
                            break;

                        case 2:
                            Console.WriteLine("Regler:");
                            Console.WriteLine("Ditt mål är att tvinga datorn att få mer än 21 poäng.");
                            Console.WriteLine("Du får poäng genom att dra kort, varje kort har 1-11 poäng.");
                            Console.WriteLine("Om du får mer än 21 poäng har du förlorat.");
                            Console.WriteLine("Både du och datorn får två kort i början. Därefter får du dra fler kort tills du är nöjd eller får över 21.");
                            Console.WriteLine("När du är färdig drar datorn kort tills den har mer poäng än dig eller över 21 poäng.");
                            break;

                        case 3:
                            Console.WriteLine("Antal vinster:");
                            Console.WriteLine("Spelare: " + vinsterspelare);
                            Console.WriteLine("Dator: " + vinsterdator);
                            break;

                        case 4:
                            Console.WriteLine("Tack för att du spelade!");
                            break;

                        default:
                            Console.WriteLine("Ogiltigt val, försök igen.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ett fel uppstod: " + ex.Message);
            }
        }
    }
}
