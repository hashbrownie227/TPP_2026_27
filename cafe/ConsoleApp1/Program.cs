using System;
using System.Collections.Generic;

class Product
{
    protected string productName;
    protected int price;
    protected string category;
    public Product(string productName = "Продукт", int price = 67, string category = "Алексей")
    {
        try
        {
            if (price <= 0) throw new Exception("Цена должна быть положительной");
            this.productName = productName;
            this.price = price;
            this.category = category;
        }
        catch (Exception)
        {
            Console.WriteLine($"Ошибка: цена должна быть натуральным числом");
            this.price = 67;
        }
    }
    public string ProductName
    {
        get
        {
            return productName;
        }
    }
    public int Price
    {
        get
        {
            return price;
        }
    }
    public string Category
    {
        get
        {
            return category;
        }
    }
}

class Food: Product
{
    static string[] categories = ["Выпечка", "Готовая еда", "Пирожные"];
    int mass;
    public Food(string productName="роллы", int price=670, string category="Готовая еда", int mass=670): base(productName, price, category)
    {
        try
        {
            if (mass <= 0) throw new Exception("Масса должна быть положительным числом");
            this.mass = mass;
        }
        catch (Exception)
        {
            Console.WriteLine($"Ошибка: масса должна быть целым положительным числом");
            this.mass = 67;
        }
    }
    public int Mass
    {
        get
        {
            return mass;
        }
    }
}
class Drink: Food
{
    static string[] categories = ["Чай", "Кофе", "Лимонад", "Бабл ти"];
    int volume;
    public Drink(string productName="Бабл ти с фейхоа", int price=670, string category="Бабл ти", int volume=500): base(productName, price, category)
    {
        try
        {
            if (volume <= 0) throw new Exception("Объём должен быть положительным числом");
            this.volume = volume;
        }
        catch (Exception)
        {
            Console.WriteLine($"Ошибка: объём должен быть целым положительным числом");
            this.volume = 500;
        }
    }
    public int Volume
    {
        get
        {
            return volume;
        }
    }
}
class Order
{
    List<Product> products;
    DateTime time;
    string clientName;
    string status;

    public Order(List<Product> products, DateTime time = default, string clientName = "Алексей", string status = "Макуин готов")
    {
        try
        {
            if (products == null || products.Count == 0) throw new Exception("Список продуктов не может быть пустым");
            this.products = products;
            this.time = time == default ? DateTime.Now : time;
            this.clientName = clientName;
            this.status = status;
        }
        catch (Exception error)
        {
            Console.WriteLine($"Ошибка: {error.Message}");
            this.products = new List<Product>();
            this.time = DateTime.Now;
            this.clientName = "Алексей";
            this.status = "Макуин готов";
        }
    }
    public List<Product> Products
    {
        get
        {
            return products;
        }
    }
    public DateTime Time
    {
        get
        {
            return time;
        }
    }
    public string ClientName
    {
        get
        {
            return clientName;
        }
    }
    public string Status
    {
        get
        {
            return status;
        }
        set
        {
            status = value;
        }
    }
}

class Program
{
    static List<Product> AddProductToMenu(Product product, List<Product> menu)
    {
        menu.Add(product);
        return menu;
    }
    static List<Product> DeleteProductFromMenu(Product product, List<Product> menu)
    {
        if (!menu.Remove(product)) Console.WriteLine("Товар не найден в меню");
        return menu;
    }
    static void GetOrder(Order order)
    {
        order.Status = "Взят в работу";
    }
    static void MakeOrder(Order order)
    {
        order.Status = "Макуин готов";
        foreach (Product product in order.Products)
        {
            if (product is Drink drink)
            {
                Console.WriteLine(@"
                   ) )
                  ( (
                   ) )
                .-------.
                |       |--.
                |  ~~~  |  |
                |  ~~~  |--'
                |       |
                '-------'
                ");
            }
            else if (product is Food food)
            {
                Console.WriteLine(@"
                ┈┈┈☆☆☆☆☆☆☆┈┈┈
                 ┈┈╭┻┻┻┻┻┻┻┻┻╮┈┈
                 ┈┈┃╱╲╱╲╱╲╱╲╱┃┈┈
                 ┈╭┻━━━━━━━━━┻╮┈
                 ┈┃╱╲╱╲╱╲╱╲╱╲╱┃┈
                 ┈┗━━━━━━━━━━━┛┈ ");
            }
            Console.WriteLine($"{product.Category} готов!");
        }
    }
    static int GetCost(Order order)
    {
        int cost = 0;
        foreach (Product product in order.Products)
        {
            cost = cost + product.Price;
        }
        return cost;
    }
    static List<Order> AddToHistory(Order order, List<Order> history)
    {
        history.Add(order);
        return history;
    }
    static void ShowMenu(List<Product> menu)
    {
        int i = 1;
        foreach(Product product in menu)
        {
            Console.WriteLine($@"{i}. Категория: {product.Category}
{product.ProductName}
Цена: {product.Price}");
            if (product is Drink drink)
            {
                Console.WriteLine($"Объем: {drink.Volume} мл");
            }
            else if (product is Food food)
            {
                Console.WriteLine($"Масса: {food.Mass} г");
            }
            i++;
        }
    }
    static void ShowHistory(List<Order> history)
    {
        foreach(Order order in history)
        {
            Console.Write("Список продуктов: ");
            foreach (Product product in order.Products) Console.Write(product.ProductName + " ");
            Console.WriteLine($@"
Время: {order.Time} 
Имя клиента: {order.ClientName}
Статус заказа: {order.Status}");
        }
    }
    static Product SelectProductFromMenu(List<Product> menu)
    {
        if (menu.Count == 0)
        {
            Console.WriteLine("Меню пусто!");
            return null;
        }
        ShowMenu(menu);
        Console.Write("Введите номер продукта: ");
        if (int.TryParse(Console.ReadLine(), out int index))
        {
            if (index == 0) return null;
            if (index >= 1 && index <= menu.Count)
            {
                return menu[index - 1];
            }
        }
        Console.WriteLine("Неверный номер.");
        return null;
    }

    static void Main()
    {
        List<Product> menu = new List<Product>();
        List<Order> history = new List<Order>();

        while (true)
        {
            Console.WriteLine("\n--- КАФЕ 'Дипсик' ---");
            Console.WriteLine("1. Добавить позицию в меню");
            Console.WriteLine("2. Удалить позицию из меню");
            Console.WriteLine("3. Просмотреть меню");
            Console.WriteLine("4. Принять заказ");
            Console.WriteLine("5. Просмотреть историю заказов");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Тип (1 - Еда, 2 - Напиток): ");
                    string type = Console.ReadLine();
                    Console.Write("Название: ");
                    string name = Console.ReadLine();
                    Console.Write("Категория: ");
                    string category = Console.ReadLine();
                    Console.Write("Цена: ");
                    int price = int.Parse(Console.ReadLine());

                    if (type == "2")
                    {
                        Console.Write("Объём (мл): ");
                        int volume = int.Parse(Console.ReadLine());
                        menu = AddProductToMenu(new Drink(name, price, category, volume), menu);
                    }
                    else
                    {
                        Console.Write("Масса (г): ");
                        int mass = int.Parse(Console.ReadLine());
                        menu = AddProductToMenu(new Food(name, price, category, mass), menu);
                    }
                    Console.WriteLine("Позиция добавлена.");
                    break;

                case "2":
                    Product toDelete = SelectProductFromMenu(menu);
                    if (toDelete != null)
                    {
                        menu = DeleteProductFromMenu(toDelete, menu);
                        Console.WriteLine("Позиция удалена.");
                    }
                    break;

                case "3":
                    ShowMenu(menu);
                    break;

                case "4":
                    List<Product> orderProducts = new List<Product>();
                    while (true)
                    {
                        Console.WriteLine("\nВыберите продукт для заказа (или 0 для завершения):");
                        Product p = SelectProductFromMenu(menu);
                        if (p == null) break;
                        orderProducts.Add(p);
                        Console.WriteLine($"Добавлено: {p.ProductName}");
                    }

                    if (orderProducts.Count > 0)
                    {
                        Console.Write("Имя клиента: ");
                        string client = Console.ReadLine();
                        
                        Order newOrder = new Order(orderProducts, DateTime.Now, client, "Принят");
                        
                        GetOrder(newOrder);
                        Console.WriteLine($"\nИтоговая сумма заказа: {GetCost(newOrder)} руб.");
                        
                        MakeOrder(newOrder);
                        history = AddToHistory(newOrder, history);
                        Console.WriteLine("Заказ добавлен в историю.");
                    }
                    break;

                case "5":
                    ShowHistory(history);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }
}