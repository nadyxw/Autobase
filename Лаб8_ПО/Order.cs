using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Autobase
{
    public class Order
    {
        public string Requirements { get; set; }
        public string Status { get; set; }
        public string Destination { get; set; }

        public Order()
        {
            Status = "Новый";
        }

        public Order(string destination, string requirements)
        {
            Destination = destination;
            Requirements = requirements;
            Status = "Новый";
        }

        ~Order()
        {
            // Деструктор
        }

        public bool CheckReq(Driver driver)
        {
            // Проверяет соответствие характеристик автомобиля требованиям заказа
            return driver.Car.Capacity >= int.Parse(Requirements);
        }
    }
}

