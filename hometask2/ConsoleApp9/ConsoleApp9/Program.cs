Console.Write("Введіть число: ");
double value = double.Parse(Console.ReadLine());

Console.Write("Введіть відсоток: ");
double percent = double.Parse(Console.ReadLine());

double result = value * percent / 100;

Console.WriteLine($"{percent}% від {value} = {result}");
