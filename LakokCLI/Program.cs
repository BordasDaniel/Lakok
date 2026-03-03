namespace LakokCLI
{
    public class Program
    {

        static List<Lako> lakok = [];
        public static List<Lako> Beolvas()
        {
            List<Lako> lakok = [];
            try
            {
                using (StreamReader sr = new("lakok.csv"))
                {
                    string elsoSor = sr.ReadLine(); // Fejléc
                    while (!sr.EndOfStream)
                    {
                        string sor = sr.ReadLine();
                        lakok.Add(new(sor));
                    }
                    return lakok;
                }
            } catch (Exception ex)
            {
                Console.WriteLine("Hiba történt a fájl beolvasása során: " + ex.Message);
                return [];
            }
        }

        public static void Tulzsufolt()
        {
            List<Lako> lakasok = lakok.GroupBy(l => l.Cim).Select(g => g.First()).ToList();

            lakasok.ForEach(l =>             {
                if (l.Tulzsufolt())
                {
                    Console.WriteLine($"Tulzsúfolt lakás: {l.Cim}");
                }
            });
        }

        public static void AtlagTartozas()
        {
            Dictionary<string, int> lakasok = new();

            lakok.ForEach(l => {
                if (lakasok.ContainsKey(l.Cim))
                {
                    lakasok[l.Cim] += l.Tartozas;
                }
                else
                {
                    lakasok[l.Cim] = l.Tartozas;
                }
            });

            int ossz = 0;
            foreach (var item in lakasok)
            {
                ossz += item.Value;
            }
            Console.WriteLine($"Lakásra lebontva: {ossz / lakok.Count}Ft");

            int osszeg = lakok.Sum(l => l.Tartozas);
            int lakokSzama = lakok.Sum(l => l.LakokSzama);
            Console.WriteLine($"Személyekre lebontva: {osszeg / lakokSzama}Ft");
        }

        static void TartozoLakasok()
        {
            
            foreach(var item in lakok)
            {
                if (item.Tulzsufolt())
                {
                    Console.WriteLine($"{item.Cim} - {item.LakokSzama} fő");
                }
            }

        }



        static void Main(string[] args)
        {
            lakok = Beolvas();
            Tulzsufolt();
            AtlagTartozas();
            TartozoLakasok();



            Console.ReadKey();
        }
    }
}
