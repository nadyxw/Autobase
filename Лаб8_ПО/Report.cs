using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Лаб8_ПО;

namespace Autobase
{
    public class Report
    {
        public string Characteristick_car { get; set; }
        public string Data { get; set; }
        public string Progress_mark { get; set; }

        public Report()
        {
            Data = DateTime.Now.ToString();
            Progress_mark = "Выполнено";
        }

        public Report(Driver driver)
        {
            Characteristick_car = $"Автомобиль: {driver.Car.Model}, Грузоподъемность: {driver.Car.Capacity}";
            Data = DateTime.Now.ToString();
            Progress_mark = "Рейс завершен";
        }

        ~Report()
        {
            // Деструктор
        }

        public void Add(string info)
        {
            Characteristick_car += $"\n{info}";
            Console.WriteLine("Информация добавлена в отчет");
        }
    }
}

