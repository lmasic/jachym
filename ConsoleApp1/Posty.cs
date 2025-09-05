using System;
namespace HelloWorld
{
  class Posty
{
        static void Main(string[] args)
        {
            int a = -4;
            int b = 4;

            Console.WriteLine("Hello sqrure!");

            /*if (a > 0)
            {
                Console.WriteLine("obsah:" + (a * a));

            }
            else
            {
                Console.WriteLine("Strana nemůže být záporná");


            }*/
            /*
            if (a < 0)
            {
                Console.WriteLine("Strana nemůže být záporná");
                return;

            }


            if (a == 0)
                {
                    Console.WriteLine("obsah: 0");
                    return;

                }


            Console.WriteLine("obsah:" + (a * a));
            */
            int c = 5;
            if (a < 0 || b < 0)
            {
                Console.WriteLine("Strany nemohou být záporné");
                return;

            }
            
             Console.WriteLine("obsah:" + (a * b));

        }
}
}