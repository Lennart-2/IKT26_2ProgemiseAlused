namespace DictionaryForeach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictionary ja foreach");

            //var on muutuja
            //miks on see vajalik
            //kui toimub andmete otsing, siis tavalises nimekirjas on
            //tuleb kogu nimekiri välja otsida, aga Dictionary puhul 
            //otsib esimese Key väärtuse abil ülesse ja on kiirem
            //Sobib nt toote ja hinna andmete kuvamiseks, riigikoodi või riigi 

            var domains = new Dictionary<string, string>()
            {
                //kaks muutujat on siin, esimene on Key ja teine on väärtus
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},
            };

            //kasutame foreachi
            int number = 1;

            foreach (var domain in domains)
            {
                Console.WriteLine($"{domain.Key} - {domain.Value} - {number}");
                number++;
            }
            int j = 0;
            foreach (var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {j}");
            }
        }
    }
}
