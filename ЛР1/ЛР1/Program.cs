using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Work1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int val, val2;
            double sumVal;

            double[] arr = { 1, 41.5, 0.95, 0.75 };
            string[] ValName = { "Доллар", "Гривна", "Евро", "Фунт" };

            Console.WriteLine("Из какой валюты вы хотите перевести?\n1. Доллар\n2. Гривна\n3. Евро\n4. Фунты\n");
            val = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("В какую валюту переводим?\n1. Доллар\n2. Гривна\n3. Евро\n4. Фунты\n");
            val2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Перевод из " + ValName[val - 1] + " в " + ValName[val2 - 1]);

            Console.WriteLine("Введите сумму:");
            sumVal = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(ValName[val - 1] + ": " + (arr[val - 1] * sumVal) + "\n" + ValName[val2 - 1] + ": " + (arr[val2 - 1] * sumVal));

        }
    }
}
