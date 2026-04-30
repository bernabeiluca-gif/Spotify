namespace Spotify
{
    internal class Program
    {
        static void nBrani(List<string> classi)
        {
            List<string> arti=new List<string>();
            string[] splitto;
            for(int i = 0; i < classi.Count; i++)
            {
                splitto = classi[i].Split("|");
                if (!arti.Contains(splitto[2]))
                {
                    arti.Add(splitto[2]);
                }
            }
            foreach(string s in arti)
            {
                Console.WriteLine(s);
            }
        }
        static void piu3Stream(List<string> brani)
        {
            string[] stream;
            long nstream;
            using(StreamWriter sw=new StreamWriter("super_streams.txt"))
            {
                foreach(string s in brani)
                {
                    stream=s.Split("|");
                    nstream=Convert.ToInt64(stream[4]);
                    if (nstream >= 3000000000)
                    {
                        sw.WriteLine(stream[1]);
                    }
                }
            }
        }
        static void tito(List<string> brani, string artista)
        {
            using(StreamWriter sw=new StreamWriter("titoli_artista.txt"))
            {
                foreach(string brano in brani)
                {
                    if (brano.Contains(artista))
                    {
                        sw.WriteLine(brano.Split("|")[1]);
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            List<string> classifica = new List<string>();
            string[] rigasplit;
            int anno = 0;

            using (StreamReader sw = new StreamReader("classifica.txt"))
            {
                sw.ReadLine();

                string riga=sw.ReadLine();

                while (riga != null)
                {
                    rigasplit=riga.Split('|');

                    anno = Convert.ToInt32(rigasplit[3]);

                    if (anno >= 2000)
                    {
                        classifica.Add(riga);
                    }

                    riga=sw.ReadLine();
                }
            }
            foreach(string riga in classifica)
            {
                Console.WriteLine(riga);
            }

            tito(classifica, "The Weeknd");
            piu3Stream(classifica);
        }
    }
}
