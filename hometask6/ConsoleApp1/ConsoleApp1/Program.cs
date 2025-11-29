Console.Write("Введіть температуру: ");
double t = double.Parse(Console.ReadLine());

Console.WriteLine("Виберіть напрямок конвертації:");
Console.WriteLine("1 - Фаренгейт → Цельсій");
Console.WriteLine("2 - Цельсій → Фаренгейт");

int mode = int.Parse(Console.ReadLine());

if (mode == 1)
{
    double c = (t - 32) * 5 / 9;
    Console.WriteLine($"Цельсій: {c:F2}");
}
else if (mode == 2)
{
    double f = t * 9 / 5 + 32;
    Console.WriteLine($"Фаренгейт: {f:F2}");
}
else
{
    Console.WriteLine("Невірний вибір!");
}
