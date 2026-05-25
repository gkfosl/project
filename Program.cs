using System;
using System.Collections.Generic;

class Program
{
    static List<Product> products = new List<Product>();
    static List<Supplier> suppliers = new List<Supplier>();
    static FileManager fm = new FileManager();

    const int W = 52; // ширина рамки заголовка

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        products = fm.LoadProducts();
        suppliers = fm.LoadSuppliers();

        while (true)
        {
            ShowHeader();
            Console.WriteLine();
            PrintMenu("Главное меню:", new string[]
            {
                "- 1 - Добавить данные",
                "- 2 - Просмотр данных",
                "- 3 - Удалить данные",
                "- 4 - Поиск / Фильтр",
                "- 5 - Итоги",
                "- 6 - Сортировка",
                "- 7 - Выход"
            });
            Console.WriteLine();
            Divider();
            Console.Write(Indent() + "Введите номер : ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": MenuAdd(); break;
                case "2": MenuView(); break;
                case "3": MenuDelete(); break;
                case "4": MenuSearch(); break;
                case "5": MenuSummary(); break;
                case "6": MenuSort(); break;
                case "7": return;
                default: ShowError("Неверный ввод, попробуйте снова"); break;
            }
        }
    }

    // добавление
    static void MenuAdd()
    {
        while (true)
        {
            ShowHeader();
            Console.WriteLine();
            PrintMenu("Меню добавления:", new string[]
            {
                "- 1 - Таблица товаров",
                "- 2 - Таблица поставщиков",
                "- 3 - Назад"
            });
            Console.WriteLine();
            Divider();
            Console.Write(Indent() + "Введите номер : ");
            string c = Console.ReadLine();
            if (c == "3") return;
            if (c == "1") AddProduct();
            else if (c == "2") AddSupplier();
            else ShowError("Неверный ввод");
        }
    }

    static void AddProduct()
    {
        ShowHeader();
        Console.WriteLine();
        try
        {
            Product p = new Product();
            p.Id = NextProductId();
            Console.Write("  НАИМЕНОВАНИЕ : "); p.Name = Console.ReadLine();
            Console.Write("  ЕД. ИЗМЕР.   : "); p.Unit = Console.ReadLine();
            Console.Write("  ЦЕНА         : "); p.Price = double.Parse(Console.ReadLine());
            Console.Write("  КОЛИЧЕСТВО   : "); p.Quantity = int.Parse(Console.ReadLine());

            if (suppliers.Count > 0)
            {
                Console.WriteLine();
                ColorLine("  Список поставщиков:", ConsoleColor.Yellow);
                foreach (Supplier s in suppliers)
                    Console.WriteLine($"    ID: {s.Id} - {s.CompanyName}");
                Console.Write("  КОД ПОСТАВЩИКА : ");
                int sid = int.Parse(Console.ReadLine());
                if (!SupplierExists(sid)) { ShowError("Неверный код поставщика"); return; }
                p.SupplierId = sid;
            }
            else
            {
                Console.Write("  КОД ПОСТАВЩИКА : "); p.SupplierId = int.Parse(Console.ReadLine());
            }

            products.Add(p);
            fm.SaveProducts(products);
            Console.WriteLine();
            Divider();
            CenterLine("Запись добавлена успешно!", ConsoleColor.Green);
        }
        catch { ShowError("Ошибка ввода"); }
        Pause();
    }

    static void AddSupplier()
    {
        ShowHeader();
        Console.WriteLine();
        try
        {
            Supplier s = new Supplier();
            s.Id = NextSupplierId();
            Console.Write("  НАЗВАНИЕ КОМПАНИИ : "); s.CompanyName = Console.ReadLine();
            Console.Write("  АДРЕС             : "); s.Address = Console.ReadLine();
            suppliers.Add(s);
            fm.SaveSuppliers(suppliers);
            Console.WriteLine();
            Divider();
            CenterLine("Запись добавлена успешно!", ConsoleColor.Green);
        }
        catch { ShowError("Ошибка ввода"); }
        Pause();
    }

    // просмотр
    static void MenuView()
    {
        while (true)
        {
            ShowHeader();
            Console.WriteLine();
            PrintMenu("Меню просмотра:", new string[]
            {
                "- 1 - Один объект по ID",
                "- 2 - Все товары (таблица)",
                "- 3 - Все поставщики (таблица)",
                "- 4 - Назад"
            });
            Console.WriteLine();
            Divider();
            Console.Write(Indent() + "Введите номер : ");
            string c = Console.ReadLine();
            if (c == "4") return;
            else if (c == "1") ViewOne();
            else if (c == "2") { ShowHeader(); Console.WriteLine(); PrintProductsTable(products); Pause(); }
            else if (c == "3") { ShowHeader(); Console.WriteLine(); PrintSuppliersTable(suppliers); Pause(); }
            else ShowError("Неверный ввод");
        }
    }

    static void ViewOne()
    {
        ShowHeader();
        Console.WriteLine();
        PrintMenu("Просмотр :: Один объект:", new string[]
        {
            "- 1 - Таблица товаров",
            "- 2 - Таблица поставщиков",
            "- 3 - Назад"
        });
        Console.WriteLine();
        Divider();
        Console.Write(Indent() + "Введите номер : ");
        string c = Console.ReadLine();
        if (c == "3") return;

        ShowHeader();
        Console.WriteLine();
        try
        {
            if (c == "1")
            {
                Console.Write("  Введите ID товара : ");
                int id = int.Parse(Console.ReadLine());
                Product? found = null;
                foreach (Product p in products)
                    if (p.Id == id) { found = p; break; }

                if (found == null) CenterLine("ID не найден!", ConsoleColor.Red);
                else
                {
                    Console.WriteLine();
                    Console.WriteLine($"  КОД          : {found.Value.Id}");
                    Console.WriteLine($"  НАИМЕНОВАНИЕ : {found.Value.Name}");
                    Console.WriteLine($"  ЕД. ИЗМЕР.   : {found.Value.Unit}");
                    Console.WriteLine($"  ЦЕНА         : {found.Value.Price:F2}");
                    Console.WriteLine($"  КОЛИЧЕСТВО   : {found.Value.Quantity}");
                    Console.WriteLine($"  ПОСТАВЩИК    : {found.Value.SupplierId}");
                }
            }
            else if (c == "2")
            {
                Console.Write("  Введите ID поставщика : ");
                int id = int.Parse(Console.ReadLine());
                Supplier? found = null;
                foreach (Supplier s in suppliers)
                    if (s.Id == id) { found = s; break; }

                if (found == null) CenterLine("ID не найден!", ConsoleColor.Red);
                else
                {
                    Console.WriteLine();
                    Console.WriteLine($"  КОД     : {found.Value.Id}");
                    Console.WriteLine($"  КОМПАНИЯ: {found.Value.CompanyName}");
                    Console.WriteLine($"  АДРЕС   : {found.Value.Address}");
                }
            }
        }
        catch { ShowError("Ошибка ввода"); }
        Pause();
    }

    // удаление
    static void MenuDelete()
    {
        ShowHeader();
        Console.WriteLine();
        PrintMenu("Меню удаления:", new string[]
        {
            "- 1 - Удалить товар по ID",
            "- 2 - Удалить поставщика по ID",
            "- 3 - Удалить товары с ценой ниже",
            "- 4 - Назад"
        });
        Console.WriteLine();
        Divider();
        Console.Write(Indent() + "Введите номер : ");
        string c = Console.ReadLine();
        if (c == "4") return;

        ShowHeader();
        Console.WriteLine();
        try
        {
            if (c == "1")
            {
                Console.Write("  Введите ID товара для удаления : ");
                int id = int.Parse(Console.ReadLine());
                int before = products.Count;
                List<Product> newList = new List<Product>();
                foreach (Product p in products)
                    if (p.Id != id) newList.Add(p);
                products = newList;
                fm.SaveProducts(products);
                if (products.Count < before) CenterLine("Запись удалена успешно!", ConsoleColor.Green);
                else CenterLine("ID не найден!", ConsoleColor.Red);
            }
            else if (c == "2")
            {
                Console.Write("  Введите ID поставщика для удаления : ");
                int id = int.Parse(Console.ReadLine());
                int before = suppliers.Count;
                List<Supplier> newList = new List<Supplier>();
                foreach (Supplier s in suppliers)
                    if (s.Id != id) newList.Add(s);
                suppliers = newList;
                fm.SaveSuppliers(suppliers);
                if (suppliers.Count < before) CenterLine("Запись удалена успешно!", ConsoleColor.Green);
                else CenterLine("ID не найден!", ConsoleColor.Red);
            }
            else if (c == "3")
            {
                Console.Write("  Удалить товары дешевле чем : ");
                double maxPrice = double.Parse(Console.ReadLine());
                int before = products.Count;
                List<Product> newList = new List<Product>();
                foreach (Product p in products)
                    if (p.Price >= maxPrice) newList.Add(p);
                products = newList;
                fm.SaveProducts(products);
                CenterLine($"Удалено записей: {before - products.Count}", ConsoleColor.Green);
            }
            else ShowError("Неверный ввод");
        }
        catch { ShowError("Ошибка ввода"); }
        Pause();
    }

    // поиск
    static void MenuSearch()
    {
        while (true)
        {
            ShowHeader();
            Console.WriteLine();
            PrintMenu("Меню поиска / фильтрации:", new string[]
            {
                "- 1 - Поиск товара по ID",
                "- 2 - Поиск товаров по коду поставщика",
                "- 3 - Товары с ценой не выше заданной",
                "- 4 - Товары по началу названия",
                "- 5 - Назад"
            });
            Console.WriteLine();
            Divider();
            Console.Write(Indent() + "Введите номер : ");
            string c = Console.ReadLine();
            if (c == "5") return;

            ShowHeader();
            Console.WriteLine();
            try
            {
                if (c == "1")
                {
                    Console.Write("  Поиск товара по ID : ");
                    int id = int.Parse(Console.ReadLine());
                    List<Product> res = new List<Product>();
                    foreach (Product p in products)
                        if (p.Id == id) res.Add(p);
                    Console.WriteLine();
                    if (res.Count == 0) CenterLine("ID не найден!", ConsoleColor.Red);
                    else { CenterLine("ID найден!", ConsoleColor.Green); PrintProductsTable(res); }
                }
                else if (c == "2")
                {
                    Console.Write("  Код поставщика : ");
                    int sid = int.Parse(Console.ReadLine());
                    List<Product> res = new List<Product>();
                    foreach (Product p in products)
                        if (p.SupplierId == sid) res.Add(p);
                    Console.WriteLine();
                    if (res.Count == 0) CenterLine("Не найдено!", ConsoleColor.Red);
                    else { CenterLine("Найдено!", ConsoleColor.Green); PrintProductsTable(res); }
                }
                else if (c == "3")
                {
                    Console.Write("  Максимальная цена : ");
                    double val = double.Parse(Console.ReadLine());
                    List<Product> res = new List<Product>();
                    foreach (Product p in products)
                        if (p.Price <= val) res.Add(p);
                    Console.WriteLine();
                    if (res.Count == 0) CenterLine("Не найдено!", ConsoleColor.Red);
                    else { CenterLine("Найдено!", ConsoleColor.Green); PrintProductsTable(res); }
                }
                else if (c == "4")
                {
                    Console.Write("  Название начинается с : ");
                    string prefix = Console.ReadLine();
                    List<Product> res = new List<Product>();
                    foreach (Product p in products)
                        if (p.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) res.Add(p);
                    Console.WriteLine();
                    if (res.Count == 0) CenterLine("Не найдено!", ConsoleColor.Red);
                    else { CenterLine($"Найдено записей: {res.Count}", ConsoleColor.Green); PrintProductsTable(res); }
                }
                else ShowError("Неверный ввод");
            }
            catch { ShowError("Ошибка ввода"); }
            Pause();
        }
    }

    // итоги
    static void MenuSummary()
    {
        while (true)
        {
            ShowHeader();
            Console.WriteLine();
            PrintMenu("Меню итогов:", new string[]
            {
                "- 1 - Всего записей во всех таблицах",
                "- 2 - Всего записей в таблице товаров",
                "- 3 - Всего записей у поставщиков",
                "- 4 - Суммарное количество всех товаров",
                "- 5 - Число товаров по началу названия",
                "- 6 - Число товаров по коду поставщика",
                "- 7 - Назад"
            });
            Console.WriteLine();
            Divider();
            Console.Write(Indent() + "Введите номер : ");
            string c = Console.ReadLine();
            if (c == "7") return;

            ShowHeader();
            Console.WriteLine();
            if (c == "1")
            {
                CenterLine($"Всего записей во всех таблицах: {products.Count + suppliers.Count}", ConsoleColor.Yellow);
            }
            else if (c == "2")
            {
                CenterLine($"Всего записей в таблице товаров: {products.Count}", ConsoleColor.Yellow);
            }
            else if (c == "3")
            {
                CenterLine($"Всего записей в таблице поставщиков: {suppliers.Count}", ConsoleColor.Yellow);
            }
            else if (c == "4")
            {
                int total = 0;
                foreach (Product p in products) total += p.Quantity;
                CenterLine($"Суммарное количество товаров: {total}", ConsoleColor.Yellow);
            }
            else if (c == "5")
            {
                Console.Write("  Название начинается с : ");
                string prefix = Console.ReadLine();
                int count = 0;
                foreach (Product p in products)
                {
                    if (p.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        ColorLine($"  Найдено (Товар): {p.Name}", ConsoleColor.Cyan);
                        count++;
                    }
                }
                Console.WriteLine();
                CenterLine($"Итого с названием \"{prefix}\": {count}", ConsoleColor.Yellow);
            }
            else if (c == "6")
            {
                Console.Write("  Код поставщика : ");
                try
                {
                    int sid = int.Parse(Console.ReadLine());
                    int count = 0;
                    foreach (Product p in products)
                        if (p.SupplierId == sid) count++;
                    CenterLine($"Товаров у поставщика {sid}: {count}", ConsoleColor.Yellow);
                }
                catch { ShowError("Ошибка ввода"); }
            }
            else ShowError("Неверный ввод");
            Pause();
        }
    }

    // сортировка
    static void MenuSort()
    {
        while (true)
        {
            ShowHeader();
            Console.WriteLine();
            PrintMenu("Меню сортировки товаров:", new string[]
            {
                "- 1 - По ID (убывание)",
                "- 2 - По ID (возрастание)",
                "- 3 - По названию (Я-А)",
                "- 4 - По названию (А-Я)",
                "- 5 - По цене (возрастание)",
                "- 6 - Назад"
            });
            Console.WriteLine();
            Divider();
            Console.Write(Indent() + "Введите номер : ");
            string c = Console.ReadLine();
            if (c == "6") return;

            ShowHeader();
            Console.WriteLine();

            if (c == "1") BubbleSortProducts("id", false);
            else if (c == "2") BubbleSortProducts("id", true);
            else if (c == "3") BubbleSortProducts("name", false);
            else if (c == "4") BubbleSortProducts("name", true);
            else if (c == "5") BubbleSortProducts("price", true);
            else { ShowError("Неверный ввод"); Pause(); continue; }

            fm.SaveProducts(products);
            CenterLine("Сортировка выполнена успешно!", ConsoleColor.Green);
            Console.WriteLine();
            PrintProductsTable(products);
            Pause();
        }
    }

    static void BubbleSortProducts(string field, bool asc)
    {
        for (int i = 0; i < products.Count - 1; i++)
        {
            for (int j = 0; j < products.Count - i - 1; j++)
            {
                bool swap = false;
                if (field == "id")
                    swap = asc ? products[j].Id > products[j + 1].Id : products[j].Id < products[j + 1].Id;
                else if (field == "name")
                    swap = asc ? string.Compare(products[j].Name, products[j + 1].Name) > 0
                               : string.Compare(products[j].Name, products[j + 1].Name) < 0;
                else if (field == "price")
                    swap = asc ? products[j].Price > products[j + 1].Price : products[j].Price < products[j + 1].Price;

                if (swap)
                {
                    Product tmp = products[j];
                    products[j] = products[j + 1];
                    products[j + 1] = tmp;
                }
            }
        }
    }

    // таблица
    static void PrintProductsTable(List<Product> list)
    {
        if (list.Count == 0) { CenterLine("Данные не найдены.", ConsoleColor.Red); return; }
        string line = "+-" + new string('-', 4) + "-+-" + new string('-', 20) + "-+-" + new string('-', 5) + "-+-" + new string('-', 8) + "-+-" + new string('-', 6) + "-+-" + new string('-', 4) + "-+";
        Console.WriteLine(line);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"| {"КОД",-4} | {"НАИМЕНОВАНИЕ",-20} | {"ЕД.",-5} | {"ЦЕНА",8} | {"КОЛ-ВО",6} | {"ПОС",4} |");
        Console.ResetColor();
        Console.WriteLine(line);
        foreach (Product p in list) p.PrintRow();
        Console.WriteLine(line);
    }

    static void PrintSuppliersTable(List<Supplier> list)
    {
        if (list.Count == 0) { CenterLine("Данные не найдены.", ConsoleColor.Red); return; }
        string line = "+-" + new string('-', 4) + "-+-" + new string('-', 25) + "-+-" + new string('-', 30) + "-+";
        Console.WriteLine(line);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"| {"КОД",-4} | {"НАЗВАНИЕ КОМПАНИИ",-25} | {"АДРЕС",-30} |");
        Console.ResetColor();
        Console.WriteLine(line);
        foreach (Supplier s in list) s.PrintRow();
        Console.WriteLine(line);
    }
    

    // меню по центру и выравнивание
    static void PrintMenu(string title, string[] items)
    {
        // длинна самой длинной строки
        int maxLen = title.Length;
        foreach (string item in items)
            if (item.Length > maxLen) maxLen = item.Length;

        // отступ
        int pad = (W - maxLen) / 2;
        if (pad < 0) pad = 0;
        string indent = "  " + new string(' ', pad);

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(indent + title);
        Console.ResetColor();
        foreach (string item in items)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(indent + item);
            Console.ResetColor();
        }
    }

    // отступ для "ввидите номер"
    static string Indent()
    {
        return "  ";
    }

    static void ShowHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  " + new string('-', W));
        string title = "\" СКЛАД \"";
        int pad = (W - title.Length) / 2;
        Console.WriteLine("  " + new string(' ', pad) + title);
        Console.WriteLine("  " + new string('-', W));
        Console.ResetColor();
    }

    static void Divider()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  " + new string('-', W));
        Console.ResetColor();
    }

    // ввод строки по центру
    static void CenterLine(string text, ConsoleColor color)
    {
        int pad = (W - text.Length) / 2;
        if (pad < 0) pad = 0;
        Console.ForegroundColor = color;
        Console.WriteLine("  " + new string(' ', pad) + text);
        Console.ResetColor();
    }

    static void ColorLine(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    static void ShowError(string msg)
    {
        Console.WriteLine();
        CenterLine($"__Ошибка: {msg}__", ConsoleColor.Red);
        Pause();
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  Для продолжения нажмите любую клавишу . . . ");
        Console.ResetColor();
        Console.ReadKey();
    }

    static bool SupplierExists(int id)
    {
        foreach (Supplier s in suppliers)
            if (s.Id == id) return true;
        return false;
    }

    static int NextProductId()
    {
        int max = 0;
        foreach (Product p in products) if (p.Id > max) max = p.Id;
        return max + 1;
    }

    static int NextSupplierId()
    {
        int max = 0;
        foreach (Supplier s in suppliers) if (s.Id > max) max = s.Id;
        return max + 1;
    }
}

