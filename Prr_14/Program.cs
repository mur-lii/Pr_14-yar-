using System;

namespace ClothingCatalog
{
    // описание структуры
    struct Catalog
    {
        public string name;     // наименование
        public int article;     // артикул
        public double price;    // цена
        public int size;        // размер
        public int quantity;    // количество
    }

    class Program
    {
        static void Main()
        {
            try
            {
                Console.Write("Введите количество товаров n: ");
                int n = int.Parse(Console.ReadLine());

                Catalog[] items = new Catalog[n];

                // 1. ввод данных
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"\n--- Товар {i + 1} ---");
                    Console.Write("Наименование: ");
                    items[i].name = Console.ReadLine();

                    Console.Write("Артикул: ");
                    items[i].article = int.Parse(Console.ReadLine());

                    Console.Write("Цена: ");
                    items[i].price = double.Parse(Console.ReadLine());

                    Console.Write("Размер: ");
                    items[i].size = int.Parse(Console.ReadLine());

                    Console.Write("Количество: ");
                    items[i].quantity = int.Parse(Console.ReadLine());
                }

                // 2. поиск по артикулу
                Console.Write("\nВведите артикул для поиска: ");
                int searchArt = int.Parse(Console.ReadLine());
                bool found = false;

                for (int i = 0; i < n; i++)
                {
                    if (items[i].article == searchArt)
                    {
                        Console.WriteLine("\nНайден товар:");
                        Console.WriteLine($"Наименование: {items[i].name}");
                        Console.WriteLine($"Артикул:      {items[i].article}");
                        Console.WriteLine($"Цена:         {items[i].price}");
                        Console.WriteLine($"Размер:       {items[i].size}");
                        Console.WriteLine($"Количество:   {items[i].quantity}");
                        found = true;
                        break;
                    }
                }

                if (!found)
                    Console.WriteLine("Товар с таким артикулом не найден.");

                // 3. подсчёт по размеру
                Console.Write("\nВведите размер для подсчёта: ");
                int searchSize = int.Parse(Console.ReadLine());

                int totalCount = 0;
                double totalSum = 0;

                for (int i = 0; i < n; i++)
                {
                    if (items[i].size == searchSize)
                    {
                        totalCount += items[i].quantity;
                        totalSum += items[i].price * items[i].quantity;
                    }
                }

                Console.WriteLine($"\nТоваров размера {searchSize}: {totalCount} шт.");
                Console.WriteLine($"Общая сумма: {totalSum:F2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}