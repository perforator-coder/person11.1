using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace person11._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            person input_class = new person();  
            Console.Write("Введите свое имя:");
            string input_text = Console.ReadLine();
            Console.Write("Введите свой возраст:");
            if (int.TryParse(Console.ReadLine(), out int input_age) == false)
            {
                Console.WriteLine("Ошибка: некорректный ввод.");
                return;
            }
            input_class.Name = input_text;
            input_class.Age = input_age;
            input_class.SayName();
        }
    }
}
