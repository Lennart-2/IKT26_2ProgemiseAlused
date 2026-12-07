namespace DictionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var countries = new Dictionary<string, string>()
            {
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},
            };

            //küsi kasutajalt riigikoodi.
            //Kui kood on sõnastikus, kuva vastava riigi nimi.
            //Kui koodi ei leidu, kuva teade: "sellist riiki ei leitud."
            //Kuva foreach-tsükliga kõik riigikoodid ja riikide nimed.
            Console.WriteLine("Sisesta riigikood");
            string code = Console.ReadLine();

            //
            if (countries.ContainsKey(code))
            {
                Console.WriteLine("Riik on: " + countries[code]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei ole");
            }
            Console.WriteLine("-----------------------------");
            foreach (var country in countries)
            {
                if (country.Key == code)
                {
                    Console.WriteLine("Riik on: " + country.Value);
                }
            }
        }
    }
}
