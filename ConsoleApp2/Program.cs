namespace ConsoleApp2
{
    public class Kocsi
    {
        public string nev;
        public int evjarat;
        public string marka;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var autok = new List<Kocsi>
            {
                new Kocsi { nev = "Golf 4", evjarat = 2002, marka = "Volkswagen" },
                new Kocsi { nev = "Astra G", evjarat = 2001, marka = "Opel" },
                new Kocsi { nev = "Civic", evjarat = 2008, marka = "Honda" },
                new Kocsi { nev = "Focus", evjarat = 2010, marka = "Ford" },
                new Kocsi { nev = "E46", evjarat = 2013, marka = "BMW" },
                new Kocsi { nev = "Clio", evjarat = 2012, marka = "Renault" },
                new Kocsi { nev = "A3", evjarat = 2015, marka = "Audi" },
                new Kocsi { nev = "Corolla", evjarat = 2005, marka = "Toyota" },
                new Kocsi { nev = "Model 3", evjarat = 2021, marka = "Tesla" },
                new Kocsi { nev = "Panda", evjarat = 2009, marka = "Fiat" }
            };

            // objektumos lekerdezesek

            autok.Where(x => x.evjarat < 2010).ToList().ForEach(x => Console.WriteLine(x.nev + " " + x.marka));

            autok.Where(x => x.evjarat % 3 == 0).Select(x => Math.Pow(x.evjarat, 5)).ToList().ForEach(x => Console.WriteLine(x));



            // atlag alattiak


            List<int> list1 = new List<int>()
            {
                1, 2, 3, 4, 5, 6, 7, 8, 6, 3, 1, 5, 6, 8, 9
            };

            list1.Where(x => x < list1.Average()).ToList().ForEach(x=> Console.WriteLine(x));

            // Kovi

            List<string> szavak = new List<string>()
            {
                "penisz", "fasz", "geci", "kurvaanyad"
            };

            szavak.Where(x => x.Length > 6 || x.Length < 6).ToList().ForEach(x=> Console.WriteLine(x));

            // Groupby geci

            List<char> chars1 = new List<char>()
            {
                'a','m','q','t','b', 'b', 'x','g','r','k','p',
                'c','v','a','l','z','n','e','s','y','d',
                'h','w','u','o','j','f','i','m','q','t',
                'b','x','g','r','k','p','c','v','a','l',
                'z','n','e','s','y','d','h','w','u','o',
                'j','f','i','m','q','t','b','x','g','r',
                'k','p','c','v','a','l','z','n','e','s',
                'y','d','h','w','u','o','j','f','i','m',
                'q','t','b','x','g','r','k','p','c','v'
            };

            var kulcs = chars1.GroupBy(x => x).OrderByDescending(y => y.Count()).First();

            Console.WriteLine(kulcs.Key);

            // van meg valami?

            List<char> clean = new List<char>()
            {
                'a','m','q','t','b', 'b', 'x','g','r','k','p',
                'c','v','a','l','z','n','e','s','y','d',
                'h','w','u','o','j','f','i','m','q','t',
                'b','x','g','r','k','p','c','v','a','l',
                'z','n','e','s','y','d','h','w','u','o',
                'j','f','i','m','q','t','b','x','g','r',
                'k','p','c','v','a','l','z','n','e','s', 'á', 'é', 'ó',
                'y','d','h','w','u','o','j','f','i','m',
                'q','t','b','x','g','r','k','p','c','v'
            };
            
            List<char> code = new List<char>()
            {
                'a', 'e', 'i', 'o', 'u'
            };

            clean.Where(x => code.Contains(x)).ToList().ForEach(y => Console.WriteLine(y));
        }
    }
}
