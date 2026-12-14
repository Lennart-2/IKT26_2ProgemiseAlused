using System.Diagnostics.Metrics;

namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            //kutsume meetodi nimega FileWordReader välja

            FileWordReader();
        }
        static void FileWordReader()
        {
            string line;
            int cnt = 0;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {

                    while(sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        ++cnt;
                        //tahan, et iga rea ees oleks reanumber
                        
                        //tahan näha iga rea taga tähemärkide arvu
                        //mida peaks tegema, et hakkaks kuvama faili sisu konsoolis?
                        Console.WriteLine(cnt + " " + line + " " + line.Length);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
