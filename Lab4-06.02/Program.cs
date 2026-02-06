using System;

Console.Write("Введите количество работников: ");
int n = int.Parse(Console.ReadLine()!);

Worker[] workers = new Worker[n];

Console.WriteLine($"Введите данные {n} работников:");
for (int i = 0; i < workers.Length; i++)
{
    Console.WriteLine($"\n--- Работник {i + 1} ---");
    Console.Write("ФИО: ");
    string fullName = Console.ReadLine()!;

    Console.Write("Должность: ");
    string position = Console.ReadLine()!;

    Console.Write("ID (число или строка): ");
    string idInput = Console.ReadLine()!;
    object id = idInput.Contains(".") ? (object)double.Parse(idInput) : idInput;

    Console.Write("Год поступления: ");
    int year = int.Parse(Console.ReadLine()!);

    workers[i] = new Worker(fullName, position, id, year);
}

Array.Sort(workers);
Console.WriteLine("\nРаботники по алфавиту:");
foreach (var w in workers)
    Console.WriteLine(w);

Console.Write("\nВведите минимальный стаж (лет): ");
int minExperience = int.Parse(Console.ReadLine()!);

Console.WriteLine($"\nРаботники со стажем > {minExperience} лет:");
bool found = false;
foreach (var w in workers)
{
    if (w.GetExperience() > minExperience)
    {
        Console.WriteLine(w);
        found = true;
    }
}
if (!found)
    Console.WriteLine("Таких работников нет");

Console.WriteLine("\nСортировка по году поступления:");
Array.Sort(workers, new WorkerCompareByYear());
foreach (var w in workers)
    Console.WriteLine(w);

Console.WriteLine("\nДемонстрация клонирования:");
Worker original = workers[0];
Worker clone = (Worker)original.Clone();
Console.WriteLine($"Оригинал: {original}");
Console.WriteLine($"Клон: {clone}");

class Worker : ICloneable, IComparable
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public object Id { get; set; }
    public int YearHired { get; set; }

    public Worker(string fullName, string position, object id, int yearHired)
    {
        FullName = fullName ?? "";
        Position = position ?? "";
        Id = id;
        YearHired = yearHired;
    }

    // ICloneable
    public object Clone()
    {
        return new Worker(FullName, Position, Id, YearHired);
    }

    // IComparable - сортировка по фамилии и инициалам
    public int CompareTo(object? obj)
    {
        if (obj is Worker worker)
            return FullName.CompareTo(worker.FullName);
        else
            throw new ArgumentException("Некорректное значение");
    }

    public int GetExperience()
    {
        return DateTime.Now.Year - YearHired;
    }

    public override string ToString()
    {
        return $"ФИО: {FullName}, Должность: {Position}, ID: {Id}, Год: {YearHired}, Стаж: {GetExperience()} лет";
    }
}

class WorkerCompareByYear : IComparer<Worker>
{
    public int Compare(Worker? x, Worker? y)
    {
        if (x is null || y is null)
            throw new ArgumentException("Некорректные значения");
        return x.YearHired.CompareTo(y.YearHired);
    }
}