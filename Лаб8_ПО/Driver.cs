using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Лаб8_ПО;

namespace Autobase
{
    public class Driver
    {
        public Car Car { get; set; }
        public string Name { get; set; }

        public Driver()
        {
        }

        public Driver(string name, Car car)
        {
            Name = name;
            Car = car;
        }

        ~Driver()
        {
            // Деструктор
        }

        public bool Share_Har(Order order)
        {
            // Поделиться характеристиками и проверить возможность принятия заказа
            if (Car.IsFunctional && order.CheckReq(this))
            {
                Console.WriteLine($"{Name} может принять заказ с автомобилем {Car.Model}");
                return true;
            }
            return false;
        }

        public Report CreateReport()
        {
            return new Report(this);
        }
    }
}
