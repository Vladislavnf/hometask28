Console.Write("Введіть шестизначне число: ");
string num = Console.ReadLine();

if (num.Length != 6)
{
    Console.WriteLine("Помилка! Число повинно бути шестизначним.");
}
else
{
    Console.Write("Введіть номер першого розряду (1–6): ");
    int p1 = int.Parse(Console.ReadLine()) - 1;

    Console.Write("Введіть номер другого розряду (1–6): ");
    int p2 = int.Parse(Console.ReadLine()) - 1;

    char[] arr = num.ToCharArray();

    (arr[p1], arr[p2]) = (arr[p2], arr[p1]);  // обмін місцями

    Console.WriteLine($"Результат: {new string(arr)}");
}
