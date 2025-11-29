Console.Write("Введіть дату (дд.мм.рррр): ");
DateTime date = DateTime.Parse(Console.ReadLine());

string season = "";
int month = date.Month;

if (month == 12 || month == 1 || month == 2) season = "Winter";
else if (month >= 3 && month <= 5) season = "Spring";
else if (month >= 6 && month <= 8) season = "Summer";
else season = "Autumn";

Console.WriteLine($"{season} {date.DayOfWeek}");
