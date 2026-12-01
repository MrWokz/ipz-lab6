# Лабораторна робота №6. Класи та об'єкти в C#

**Мета:** створювати класи, об'єкти, конструктори, застосовувати інкапсуляцію.

## Що реалізовано (`Program.cs`)
- `StudentPlain`: клас з відкритими полями `name`, `age`, `grade` і методом `ShowInfo()`.
- `Student`: конструктор, **приватні поля** та публічні властивості `Name`, `Age`, `Grade` (у `Age` є перевірка коректності).
- Список із трьох студентів і виведення через `foreach`.
- Додаткове: `Rectangle` із методом `CalculateArea()`.
- **Самостійна робота:** `Car` (марка, рік, пробіг, `Drive()`, конструктор) та `Book` (`DisplayInfo()`), кілька об'єктів у списку.

## Запуск
```powershell
dotnet run --project Lab06_ClassesObjects
```

## Результат виконання
```text
=== Клас Student із полями ===
Name: Olena, Age: 19, Grade: 91,5
Student: Olena, Grade: 91,5

=== Student: конструктор і властивості ===
Name: Andrii, Age: 20, Grade: 85
Нова оцінка через властивість: 88,5
Вік після спроби записати -5: 20

=== Список студентів ===
Name: Olena, Age: 19, Grade: 91,5
Name: Andrii, Age: 20, Grade: 85
Name: Maryna, Age: 18, Grade: 78,3

=== Rectangle ===
Rectangle 3 x 4: area = 12
Rectangle 10 x 2,5: area = 25
Rectangle 7 x 7: area = 49

=== Car ===
Car: Toyota, 2018, пробіг 85000 км
Toyota проїхав 150 км
Toyota проїхав 75 км
Car: Toyota, 2018, пробіг 85225 км

=== Book ===
"Kobzar" — Taras Shevchenko, 1840
"Lisova pisnia" — Lesya Ukrainka, 1911
"Tini zabutykh predkiv" — Mykhailo Kotsiubynsky, 1911
```
