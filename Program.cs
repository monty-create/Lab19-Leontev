string slovo = "Программирование";

Console.WriteLine("Строка: " + slovo);
Console.WriteLine("Количество символов: " + slovo.Length);
Console.WriteLine("Первый символ: " + slovo[0]);
Console.WriteLine("Последний символ: " + slovo[slovo.Length - 1]);


Console.WriteLine();
string tekst2 = "   Я ИЗУЧАЮ C#   ";
string tekst2Obrez = tekst2.Trim();
string tekst2Mal = tekst2Obrez.ToLower();

Console.WriteLine(tekst2Mal);


Console.WriteLine();
string soobsh = "Практическая работа по C#";

Console.WriteLine("Есть слово работа: " + soobsh.Contains("работа"));
Console.WriteLine("Есть слово Python: " + soobsh.Contains("Python"));
Console.WriteLine("Начинается с Практическая: " + soobsh.StartsWith("Практическая"));
Console.WriteLine("Заканчивается на C#: " + soobsh.EndsWith("C#"));


Console.WriteLine();
string tekst4 = "Программирование на C#";

int poz1 = tekst4.IndexOf("C");
int poz2 = tekst4.IndexOf("на");
int poz3 = tekst4.IndexOf("Python");

Console.WriteLine("Позиция C: " + poz1);
Console.WriteLine("Позиция на: " + poz2);
Console.WriteLine("Позиция Python: " + poz3);


Console.WriteLine();
string tekst5 = "Я изучаю Python. Python интересен.";
string tekst5Novyi = tekst5.Replace("Python", "C#");

Console.WriteLine("Исходная строка: " + tekst5);
Console.WriteLine("После замены: " + tekst5Novyi);


Console.WriteLine();
string cveta = "красный;зелёный;синий;жёлтый";
string[] massivCvetov = cveta.Split(';');

Console.WriteLine("Количество цветов: " + massivCvetov.Length);

foreach (string cv in massivCvetov)
{
    Console.WriteLine(cv);
}

string sklei = string.Join(" / ", massivCvetov);
Console.WriteLine(sklei);


Console.WriteLine();
string opis = "   Я ИЗУЧАЮ C# И МЕТОДЫ СТРОК   ";
string opisObrez = opis.Trim();
string opisMal = opisObrez.ToLower();
string[] slovaOpis = opisMal.Split(' ');

Console.WriteLine("Без пробелов: " + opisObrez);
Console.WriteLine("Нижний регистр: " + opisMal);
Console.WriteLine("Содержит c#: " + opisMal.Contains("c#"));
Console.WriteLine("Количество частей: " + slovaOpis.Length);


Console.WriteLine();
// задание А
string imya = "   Иван ПЕТРОВ   ";
string imyaObrez = imya.Trim();
string imyaMal = imyaObrez.ToLower();

Console.WriteLine(imyaMal);


Console.WriteLine();
// задание Б
string tekstJava = "Я изучаю Java. Java используется в разработке.";
string tekstJavaNovyi = tekstJava.Replace("Java", "C#");

Console.WriteLine(tekstJavaNovyi);


Console.WriteLine();
// вариант 1
string var1Stroka = "   Практическая работа   ";
string var1Obrez = var1Stroka.Trim();

Console.WriteLine("[" + var1Obrez + "]");


Console.WriteLine();
// вариант 2
string var2Stroka = "методы обработки строк";
string var2Verh = var2Stroka.ToUpper();

Console.WriteLine(var2Verh);