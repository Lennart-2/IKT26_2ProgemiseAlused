namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kutsu meetod välja");

            //tee meetod SayHello ja SayGoodbye
            //mõlema meetodi sees on tekst, mis ütleb vastavalt 
            //Hello ja Goodbye
            SayHello();
            SayGoodbye();
        }


        static void SayHello()
        {
            Console.WriteLine("Hello");
        }

        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye");
        }
    }
}
