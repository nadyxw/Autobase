using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autobase
{
    public class Dispatcher
    {
        public string Name { get; set; }
        private List<Driver> drivers = new List<Driver>();

        public Dispatcher()
        {
            Name = "Диспетчер";
        }

        public Dispatcher(string name)
        {
            Name = name;
        }

        ~Dispatcher()
        {
            // Деструктор
        }

        public bool CheckHar(Order order)
        {
            Console.WriteLine($"\n{Name} ищет водителя для заказа: {order.Destination} (требования: {order.Requirements})");

            foreach (var driver in drivers)
            {
                if (driver.Share_Har(order))
                {
                    Console.WriteLine($"Найден водитель: {driver.Name}");
                    driver.Car.IsFunctional = false; // Водитель занят
                    order.Status = "Выполняется";
                    return true;
                }
            }

            Console.WriteLine("Не найден подходящий водитель");
            return false;
        }

        public void Close_order(Order order)
        {
            order.Status = "Завершен";
            Console.WriteLine($"Заказ {order.Destination} закрыт");
        }

        public void AddDriver(Driver driver)
        {
            drivers.Add(driver);
        }
    }
}

