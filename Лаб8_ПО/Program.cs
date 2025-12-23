using Autobase;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;

namespace Autobase
{
    class Program
    {
        static List<Driver> drivers = new List<Driver>();
        static List<Order> orders = new List<Order>();
        static Dispatcher dispatcher = new Dispatcher("Светлана");

        static void Main(string[] args)
        {
            InitializeData();

            byte selectItem = 0;
            while (selectItem != 5)
            {
                ShowMenu();
                string input = Console.ReadLine();

                if (byte.TryParse(input, out selectItem))
                {
                    ProcessMenuSelection(selectItem);
                }
                else
                {
                    Console.WriteLine("Ошибка ввода! Введите число от 1 до 5");
                    selectItem = 0;
                }

                if (selectItem != 5)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("Работа программы завершена");
        }

        static void InitializeData()
        {
            // Создаем начальные данные
            Car car1 = new Car("Газель", 1500);
            Car car2 = new Car("Камаз", 5000);
            Car car3 = new Car("Форд", 2000);

            drivers.Add(new Driver("Сергей", car1));
            drivers.Add(new Driver("Николай", car2));
            drivers.Add(new Driver("Игорь", car3));

            foreach (var driver in drivers)
            {
                dispatcher.AddDriver(driver);
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("------------------------------------");
            Console.WriteLine("    СИСТЕМА УПРАВЛЕНИЯ АВТОБАЗОЙ    ");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("1 - Показать всех водителей");
            Console.WriteLine("2 - Добавить новый заказ");
            Console.WriteLine("3 - Найти водителя для заказа");
            Console.WriteLine("4 - Показать все заказы");
            Console.WriteLine("5 - Выход");
            Console.Write("-> ");
        }

        static void ProcessMenuSelection(byte selection)
        {
            switch (selection)
            {
                case 1:
                    ShowAllDrivers();
                    break;
                case 2:
                    AddNewOrder();
                    break;
                case 3:
                    FindDriverForOrder();
                    break;
                case 4:
                    ShowAllOrders();
                    break;
                case 5:
                    // Выход из программы
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню!");
                    break;
            }
        }

        static void ShowAllDrivers()
        {
            Console.WriteLine("\n------------------------");
            Console.WriteLine("    СПИСОК ВОДИТЕЛЕЙ    ");
            Console.WriteLine("--------------------------");
            for (int i = 0; i < drivers.Count; i++)
            {
                var driver = drivers[i];
                string status = driver.Car.IsFunctional ? "Свободен" : "Занят";
                Console.WriteLine($"{i + 1}. {driver.Name} - {driver.Car.Model} " +
                                $"(грузоподъемность: {driver.Car.Capacity}кг) - {status}");
            }
        }

        static void AddNewOrder()
        {
            Console.WriteLine("\n----------------------------------");
            Console.WriteLine("      ДОБАВЛЕНИЕ НОВОГО ЗАКАЗА    ");
            Console.WriteLine("----------------------------------");

            Console.Write("Введите пункт назначения: ");
            string destination = Console.ReadLine();

            int capacityRequired = 0;
            bool correctInput = false;

            do
            {
                Console.Write("Введите требуемую грузоподъемность (кг): ");
                string input = Console.ReadLine();
                correctInput = int.TryParse(input, out capacityRequired);

                if (!correctInput || capacityRequired <= 0)
                {
                    Console.WriteLine("Ошибка ввода! Введите положительное число");
                    correctInput = false;
                }
            }
            while (!correctInput);

            Order newOrder = new Order(destination, capacityRequired.ToString());
            orders.Add(newOrder);

            Console.WriteLine($"Заказ в {destination} успешно добавлен!");
        }

        static void FindDriverForOrder()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Нет доступных заказов. Сначала добавьте заказ.");
                return;
            }

            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine("      ВЫБОР ЗАКАЗА ДЛЯ ПОИСКА ВОДИТЕЛЯ    ");
            Console.WriteLine("------------------------------------------");
            for (int i = 0; i < orders.Count; i++)
            {
                var order = orders[i];
                Console.WriteLine($"{i + 1}. {order.Destination} " +
                                $"(требуется: {order.Requirements}кг) - {order.Status}");
            }

            Console.Write("Выберите номер заказа: ");
            if (int.TryParse(Console.ReadLine(), out int orderIndex) &&
                orderIndex > 0 && orderIndex <= orders.Count)
            {
                Order selectedOrder = orders[orderIndex - 1];

                if (selectedOrder.Status == "Выполняется")
                {
                    Console.WriteLine("Этот заказ уже выполняется!");
                    return;
                }

                if (dispatcher.CheckHar(selectedOrder))
                {
                    // Создаем отчет после выполнения заказа
                    foreach (var driver in drivers)
                    {
                        if (!driver.Car.IsFunctional)
                        {
                            Report report = driver.CreateReport();
                            report.Add($"Выполнен рейс в {selectedOrder.Destination}");
                            Console.WriteLine($"Создан отчет: {report.Characteristick_car}");
                            driver.Car.IsFunctional = true; // Освобождаем водителя
                            break;
                        }
                    }

                    dispatcher.Close_order(selectedOrder);
                }
            }
            else
            {
                Console.WriteLine("Неверный номер заказа!");
            }
        }

        static void ShowAllOrders()
        {
            Console.WriteLine("\n-------------------");
            Console.WriteLine("     ВСЕ ЗАКАЗЫ    ");
            Console.WriteLine("-------------------");
            if (orders.Count == 0)
            {
                Console.WriteLine("Заказов нет");
                return;
            }

            for (int i = 0; i < orders.Count; i++)
            {
                var order = orders[i];
                Console.WriteLine($"{i + 1}. {order.Destination} - " +
                                $"{order.Requirements}кг - {order.Status}");
            }
        }
    }
}
