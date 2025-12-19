using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ЛР1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int min, max, Numb, RandNumb;
            int counter = 10;

            Console.WriteLine("Выберите минимальное целое число: ");
            min = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Выберите максимальное целое число: ");
            max = Convert.ToInt32(Console.ReadLine());

            Random rand = new Random();
            RandNumb = rand.Next(min, max);

            while (counter > 0)
            {
                Console.WriteLine("Осталось попыток: " + counter);
                Console.WriteLine("Введите ваше число: ");
                Numb = Convert.ToInt32(Console.ReadLine());

                if (Numb < RandNumb)
                {
                    Console.WriteLine("Ваше число меньше загаданого.");
                }
                else if (Numb > RandNumb)
                {
                    Console.WriteLine("Ваше число больше загаданого.");
                }
                else
                {
                    Console.WriteLine("Вы угадали!");

                    break;
                }

                counter--;

                if (counter == 0)
                {
                    Console.WriteLine("Вы проиграли. Число было: " + RandNumb);
                }
            }
        }

    }
}
