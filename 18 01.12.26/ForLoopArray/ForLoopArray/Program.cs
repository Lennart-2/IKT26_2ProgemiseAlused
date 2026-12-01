namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //vaja teha string array H, e, l, l, o
            //kasuta for loopi iga tähe välja printimisel
            string[] array = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }

            //kasutage foreachi, et saada sama tulemus, mis for loopiga 
            foreach (var letter in array)
            {
                Console.WriteLine(letter);
            }
        }
    }
}
