Console.WriteLine("Введи a");
double a = double.Parse(Console.ReadLine());
Console.WriteLine("Введи b");
int b = int.Parse(Console.ReadLine());
const double e = Math.E;
const double pi = Math.PI;
double itog = pi * (Math.Log(Math.Pow(b, 5), e) / (Math.Sin(a) + 1));
Console.WriteLine("{0:f2}", itog);
Console.ReadKey(); 