namespace IfElseMethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //teha meetod nimega Bike ja kutsuda see Main meetodis välja
            //Bike meetodis kuvab, et see on Bike või midagu muud 
            Bike();
        }

        static void Bike()
        {
            Console.WriteLine("Kui tahad siis kirjuta Bike");
            string input = Console.ReadLine();

            if (input == "Bike")
            {
                Console.WriteLine("See on Bike");
            }
            else
            {
                Console.WriteLine("See ei ole Bike");
            }
        }
    }
}
