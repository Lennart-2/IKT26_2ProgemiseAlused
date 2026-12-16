namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kutsu Counter classi all olev meetod välja" +
                "ShowNumber meetod välja");

            //kui soovin teisest classist meetodi esile kutsuda
            Counter counter = new Counter();
            //meetodi kutsumine
            counter.ShowNumber();
        }
    }
    //tegime sama faili sisse classi
    class Counter
    {
        //muutuja koos väärtusega
        public int number = 5;

        //meetod
        public void ShowNumber()
        {
            Console.WriteLine(number);
        }
    }
}
