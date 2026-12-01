// Лабораторна робота №6. Класи та об'єкти в C#: основи об'єктно-орієнтованого підходу.
Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------- 1–3. Клас з відкритими полями, ініціалізація, метод ----------
Console.WriteLine("=== Клас Student із полями ===");
var first = new StudentPlain();
first.name = "Olena";
first.age = 19;
first.grade = 91.5;
Console.WriteLine("Name: " + first.name + ", Age: " + first.age + ", Grade: " + first.grade);
first.ShowInfo();

// ---------- 4. Конструктор та інкапсуляція (private поля + властивості) ----------
Console.WriteLine();
Console.WriteLine("=== Student: конструктор і властивості ===");
var s1 = new Student("Andrii", 20, 85.0);
s1.ShowInfo();
s1.Grade = 88.5;                    // запис через властивість
Console.WriteLine("Нова оцінка через властивість: " + s1.Grade);
s1.Age = -5;                        // некоректне значення відхиляється в set
Console.WriteLine("Вік після спроби записати -5: " + s1.Age);

// ---------- 5. Кілька об'єктів у списку ----------
Console.WriteLine();
Console.WriteLine("=== Список студентів ===");
var students = new List<Student>
{
    new Student("Olena", 19, 91.5),
    new Student("Andrii", 20, 85.0),
    new Student("Maryna", 18, 78.3),
};
foreach (var s in students)
    s.ShowInfo();

// ---------- 6. Додаткове: Rectangle ----------
Console.WriteLine();
Console.WriteLine("=== Rectangle ===");
var rectangles = new[]
{
    new Rectangle(3, 4),
    new Rectangle(10, 2.5),
    new Rectangle(7, 7),
};
foreach (var r in rectangles)
    Console.WriteLine($"Rectangle {r.width} x {r.height}: area = {r.CalculateArea()}");

// ======================= Самостійна робота =======================
Console.WriteLine();
Console.WriteLine("=== Car ===");
var car = new Car("Toyota", 2018, 85000);
car.ShowInfo();
car.Drive(150);
car.Drive(75);
car.ShowInfo();

Console.WriteLine();
Console.WriteLine("=== Book ===");
var books = new List<Book>
{
    new Book("Kobzar", "Taras Shevchenko", 1840),
    new Book("Lisova pisnia", "Lesya Ukrainka", 1911),
    new Book("Tini zabutykh predkiv", "Mykhailo Kotsiubynsky", 1911),
};
foreach (var b in books)
    b.DisplayInfo();

// ==================== Класи ====================

class StudentPlain
{
    public string name = "";
    public int age;
    public double grade;

    public void ShowInfo()
    {
        Console.WriteLine("Student: " + name + ", Grade: " + grade);
    }
}

class Student
{
    // Інкапсуляція: поля приховано, доступ — через властивості.
    private string name;
    private int age;
    private double grade;

    public Student(string n, int a, double g)
    {
        name = n;
        age = a;
        grade = g;
    }

    public string Name { get { return name; } set { name = value; } }

    public int Age
    {
        get { return age; }
        set { if (value > 0) age = value; } // перевірка коректності
    }

    public double Grade
    {
        get { return grade; }
        set { grade = value; }
    }

    public void ShowInfo()
    {
        Console.WriteLine("Name: " + Name + ", Age: " + Age + ", Grade: " + Grade);
    }
}

class Rectangle
{
    public double width;
    public double height;

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    public double CalculateArea()
    {
        return width * height;
    }
}

class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public int Mileage { get; private set; }

    public Car(string brand, int year, int mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    public void Drive(int km)
    {
        Mileage += km;
        Console.WriteLine($"{Brand} проїхав {km} км");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Car: {Brand}, {Year}, пробіг {Mileage} км");
    }
}

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"\"{Title}\" — {Author}, {Year}");
    }
}
