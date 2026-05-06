namespace kerites_PLD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<kerites> telkek = new List<kerites>();

            int paros = 2;
            int paratlan = 1;

            using (StreamReader sr = new StreamReader("kerites.txt"))
            {
                while (!sr.EndOfStream)
                {
                    string[] adatok = sr.ReadLine().Split(' ');
                    kerites k = new kerites();
                    k.Oldal = int.Parse(adatok[0]);
                    k.Nagysag = int.Parse(adatok[1]);
                    k.Szin = char.Parse(adatok[2]);

                    if (k.Oldal == 1)
                    {
                        k.Hazszam = paratlan;
                        paratlan += 2;
                    }
                    else
                    {
                        k.Hazszam = paros;
                        paros += 2;
                    }

                    telkek.Add(k);
                }
            }

            Console.WriteLine($"Az eladott telkek száma: {telkek.Count}");

            kerites utso = telkek.Last();

            if (utso.Oldal == 1)
            {
                Console.WriteLine("Az utolsó telek egy páratlan oldali telek.");
            }
            else
            {
                Console.WriteLine("Az utolsó telek egy páros oldali telek.");
            }
            Console.WriteLine($"Az utolsó telek házszáma: {utso.Hazszam}");


            List<kerites> paratlanOldal = telkek.Where(p => p.Oldal == 1).ToList();

            for (int i = 0; i < paratlanOldal.Count; i++)
            {
                if (paratlanOldal[i].Szin == paratlanOldal[i + 1].Szin && paratlanOldal[i].Szin != ':' && paratlanOldal[i].Szin != '#')
                {
                    Console.WriteLine($"A {paratlanOldal[i].Hazszam} ház színe megegyezik a szomszédéval.");
                    break;
                }
            }

            Console.WriteLine("Adjon meg egy házszámott: ");
            int hazszam = int.Parse(Console.ReadLine());

            kerites kereset = telkek.First(kellet => kellet.Hazszam == hazszam);
            Console.WriteLine($"A keresett ház színe: {kereset.Szin}");

            char ujSzin = 'A';

            List<kerites> azonosOldal = telkek.Where(o => o.Oldal == kereset.Oldal).OrderBy(k => k.Hazszam).ToList();

            int index = azonosOldal.FindIndex(i => i.Hazszam == hazszam);

            for (char c = 'A'; c <= 'Z'; c++ )
            {
                bool jo = c != kereset.Szin;

                if(index > 0 && azonosOldal[index - 1].Szin == c)
                {
                    jo = false;
                }
                if(index < azonosOldal.Count - 1 && azonosOldal[index + 1].Szin == c)
                {
                    jo = false;
                }
                if(jo)
                {
                    ujSzin = c;
                    break;
                }
            }

            Console.WriteLine($"Lehetséges (új) festési szín: {ujSzin}");


            using (StreamWriter sw = new StreamWriter("kerites_eredmeny.txt"))
            {
                foreach (kerites k in paratlanOldal)
                {
                    sw.Write(new string(k.Szin, k.Nagysag));
                }
                sw.WriteLine();
                foreach(kerites k in paratlanOldal)
                {
                    string haz = k.Hazszam.ToString();
                    sw.Write(haz);

                    for(int i = haz.Length;i < k.Nagysag;i++)
                    {
                        sw.Write(" ");
                    }
                }
            }
        }
    }
}
