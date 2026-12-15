namespace Shapes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool system = true;

            while (system)
            {
                Console.WriteLine("Millist kujundit soovid?");
                Console.WriteLine("Valikud: ruut, ristkülik, püramiid");
                string shape = Console.ReadLine().ToLower();


                if (shape == "ruut")
                {
                    DrawSquare();
                }
                else if (shape == "ristkülik")
                {
                    DrawRectangle();
                }
                else if (shape == "püramiid")
                {
                    DrawPyramid();
                }
                else
                {
                    Console.WriteLine("Vale kujund");
                }

                string answer;
                if (true)
                {
                    Console.WriteLine("Kas soovite sisestada uut kujundit? (jah/ei)");
                    answer = Console.ReadLine().Trim().ToLower();

                    if (answer == "jah")
                    {
                        system = true;
                        break;
                    }
                    else if (answer == "ei")
                    {
                        system = false;
                        break;

                    }
                    else
                    {
                        Console.WriteLine("Palun sisesta ainult 'jah' või 'ei'.");
                    }
                }





                static void DrawSquare()
                {
                    Console.WriteLine("Sisesta ruudu külje pikkus:");
                    int side = int.Parse(Console.ReadLine());

                    for (int i = 0; i < side; i++)
                    {
                        for (int j = 0; j < side; j++)
                        {
                            Console.Write("*");
                        }
                        Console.WriteLine();
                    }

                    int perimeter = 4 * side;
                    int area = side * side;

                    Console.WriteLine($"Ruudu ümbermõõt on {perimeter} ja pindala on {area} ühikut.");

                }



            }
        }



        static void DrawRectangle()
        {
            Console.WriteLine("Sisesta ristküliku pikkus:");
            int length = int.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta ristküliku laius:");
            int width = int.Parse(Console.ReadLine());

            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    Console.Write("*");



                }
                Console.WriteLine();
            }

            int perimeter = 2 * (length + width);
            int area = length * width;

            Console.WriteLine($"Ristküliku ümbermõõt on {perimeter} ja pindala on {area} ühikut.");
        }

        static void DrawPyramid()
        {
            Console.WriteLine("Sisesta püramiidi kõrgus:");
            int height = int.Parse(Console.ReadLine());

            for (int i = 1; i < height; i++)
            {
                Console.WriteLine(new string('*', i));
            }

            double area = 0.5 * height * height;
            double perimeter = 2 * (height + Math.Sqrt(2) * height);

            Console.WriteLine($"püramiidi pindala on {area:F2} ja ümbermõõt on {perimeter:F2} ühikut.");
        }
    }
}
