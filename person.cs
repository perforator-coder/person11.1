using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace person11._1
{
    internal class person
    {
        private string name;
        private int age;
        private bool error;
        private bool error_name;

        public string Name {
            get { return name; }
            set {
                if (String.IsNullOrWhiteSpace(value) == true)
                {
                    Console.WriteLine("Ошибка: имя не может быть null или пустым.");
                    error_name = true;
                }
                else
                {
                    name = value;
                    error_name = false;
                }
            }
        }
        public int Age {
            get { return age; }
            set {
                if (value < 0 || value > 120)
                {
                    Console.WriteLine("Ошибка: Число не в диапозоне(0-120).");
                    error = true;
                }
                else { 
                    age = value;
                    error = false;
                }
            }
        }
        public void SayName() {
            if (error == false && error_name == false)
            {
                Console.WriteLine($"Привет,я {name},мне {age} лет.");
            }

        }
    }
}
