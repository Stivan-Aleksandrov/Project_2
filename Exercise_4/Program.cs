namespace Exercise_4
{
    internal class Program
    {
        static List<Car> cars = new List<Car>();
        const int CurrentYear = 2026;
        static void Main(string[] args)
        {
            int choice = -1;
            while (choice != 0)
            {
                Console.WriteLine("\n======== АВТОКЪЩА - МЕНЮ ========");
                Console.WriteLine("1. Въвеждане на автомобил");
                Console.WriteLine("2. Списък на всички автомобили");
                Console.WriteLine("3. Справка по марка");
                Console.WriteLine("4. Справка по ценови интервал");
                Console.WriteLine("5. Актуализиране на данни за автомобил");
                Console.WriteLine("6. Изтриване на автомобил по Номер");
                Console.WriteLine("7. Изтриване по марка");
                Console.WriteLine("8. Средна възраст на автомобилите");
                Console.WriteLine("9. Най-старата кола в автокъщата");
                Console.WriteLine("10. Най-новата кола от дадена марка");
                Console.WriteLine("11. Сортиране по цена");
                Console.WriteLine("0. Изход");
                Console.WriteLine("=================================");
                Console.Write("Изберете опция: ");

                choice = int.Parse(Console.ReadLine());

                if (choice == 1) AddCar();
                else if (choice == 2) PrintAllCars();
                else if (choice == 3) SearchByBrand();
                else if (choice == 4) SearchByPriceRange();
                else if (choice == 5) UpdateCar();
                else if (choice == 6) DeleteCarById();
                else if (choice == 7) DeleteByBrand();
                else if (choice == 8) CalculateAverageAge();
                else if (choice == 9) PrintOldestCar();
                else if (choice == 10) NewestCarOfBrand();
                else if (choice == 11) SortByPrice();
                else if (choice == 0) Console.WriteLine("Край на програмата!");
                else Console.WriteLine("Грешен избор!");
            }
        }

        // --- Етап 1 ---

        static void AddCar()
        {
            Car newCar = new Car();
            Console.WriteLine("\n--- Въвеждане на нов автомобил ---");
            Console.Write("Номер на собственик: "); newCar.OwnerId = Console.ReadLine();
            Console.Write("Номер на автомобил: "); newCar.CarId = Console.ReadLine();
            Console.Write("Номер на двигател: "); newCar.EngineNumber = Console.ReadLine();
            Console.Write("Номер на купе: "); newCar.ChassisNumber = Console.ReadLine();
            Console.Write("Марка: "); newCar.Brand = Console.ReadLine();

            Console.Write("Цена: ");
            newCar.Price = double.Parse(Console.ReadLine());

            Console.Write("Година на производство: ");
            newCar.Year = int.Parse(Console.ReadLine());

            cars.Add(newCar);
            Console.WriteLine("Автомобилът е добавен успешно!");
        }

        static void PrintSingleCar(Car car)
        {
            Console.WriteLine($"{car.OwnerId,-15} {car.CarId,-15} {car.EngineNumber,-15} {car.ChassisNumber,-15} {car.Brand,-15} {car.Price,-10} {car.Year,-10}");
        }

        static void PrintAllCars()
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("\nНяма въведени автомобили.");
                return;
            }

            Console.WriteLine("\n-------------------------------------------------------------------------------------------------------------");
            Console.WriteLine($"{"Собственик",-15} {"Автомобил №",-15} {"Двигател №",-15} {"Купе №",-15} {"Марка",-15} {"Цена",-10} {"Година",-10}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------");

            foreach (Car car in cars)
            {
                PrintSingleCar(car);
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------");
        }

        // --- Етап 2 ---

        static void SearchByBrand()
        {
            Console.Write("\nВъведете марка за търсене: ");
            string brand = Console.ReadLine();

            bool found = false;
            foreach (Car car in cars)
            {
                if (car.Brand == brand)
                {
                    PrintSingleCar(car);
                    found = true;
                }
            }

            if (found == false) Console.WriteLine("Няма намерени коли от тази марка.");
        }

        static void SearchByPriceRange()
        {
            Console.Write("\nВъведете минимална цена: ");
            double minPrice = double.Parse(Console.ReadLine());
            Console.Write("Въведете максимална цена: ");
            double maxPrice = double.Parse(Console.ReadLine());

            bool found = false;
            foreach (Car car in cars)
            {
                if (car.Price >= minPrice && car.Price <= maxPrice)
                {
                    PrintSingleCar(car);
                    found = true;
                }
            }

            if (found == false) Console.WriteLine("Няма намерени коли в този ценови интервал.");
        }

        static void UpdateCar()
        {
            Console.Write("\nВъведете Номер на автомобил за актуализация: ");
            string targetId = Console.ReadLine();

            for (int i = 0; i < cars.Count; i++)
            {
                if (cars[i].CarId == targetId)
                {
                    Console.Write("Въведете нова цена: ");
                    cars[i].Price = double.Parse(Console.ReadLine());
                    Console.Write("Въведете нов собственик: ");
                    cars[i].OwnerId = Console.ReadLine();
                    Console.WriteLine("Данните са актуализирани!");
                    return;
                }
            }
            Console.WriteLine("Кола с такъв номер не е намерена.");
        }

        static void DeleteCarById()
        {
            Console.Write("\nВъведете Номер на автомобил за изтриване: ");
            string targetId = Console.ReadLine();

            for (int i = 0; i < cars.Count; i++)
            {
                if (cars[i].CarId == targetId)
                {
                    cars.RemoveAt(i);
                    Console.WriteLine("Автомобилът е изтрит успешно.");
                    return;
                }
            }
            Console.WriteLine("Кола с такъв номер не е намерена.");
        }

        static void DeleteByBrand()
        {
            Console.Write("\nВъведете марка за изтриване: ");
            string brand = Console.ReadLine();

            int count = 0;
            for (int i = cars.Count - 1; i >= 0; i--)
            {
                if (cars[i].Brand == brand)
                {
                    cars.RemoveAt(i);
                    count++;
                }
            }
            Console.WriteLine($"Изтрити са {count} автомобила от марка {brand}.");
        }

        // --- Етап 3 ---

        static void CalculateAverageAge()
        {
            if (cars.Count == 0) return;

            double sumAge = 0;
            foreach (Car car in cars)
            {
                sumAge += (CurrentYear - car.Year);
            }

            double average = sumAge / cars.Count;
            Console.WriteLine($"\nСредната възраст на автомобилите е: {average} години.");
        }

        static void PrintOldestCar()
        {
            if (cars.Count == 0) return;

            Car oldest = cars[0];

            foreach (Car car in cars)
            {
                if (car.Year < oldest.Year)
                {
                    oldest = car;
                }
            }

            Console.WriteLine("\n--- Най-старата кола ---");
            PrintSingleCar(oldest);
        }

        static void NewestCarOfBrand()
        {
            Console.Write("\nВъведете марка: ");
            string brand = Console.ReadLine();

            Car newest = null;

            foreach (Car car in cars)
            {
                if (car.Brand == brand)
                {
                    if (newest == null || car.Year > newest.Year)
                    {
                        newest = car;
                    }
                }
            }

            if (newest != null)
            {
                Console.WriteLine($"\n--- Най-новата кола от марка {brand} ---");
                PrintSingleCar(newest);
            }
            else
            {
                Console.WriteLine("Няма такава марка в автокъщата.");
            }
        }

        static void SortByPrice()
        {
            if (cars.Count == 0) return;
            for (int i = 0; i < cars.Count - 1; i++)
            {
                for (int j = 0; j < cars.Count - i - 1; j++)
                {
                    if (cars[j].Price > cars[j + 1].Price)
                    {
                        Car temp = cars[j];
                        cars[j] = cars[j + 1];
                        cars[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("\nАвтомобилите са сортирани по цена (възходящ ред).");
            PrintAllCars();
        }
    }
}