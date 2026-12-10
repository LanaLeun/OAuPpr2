Console.WriteLine("Перевод из двоичной в десятичную");
int a = Convert.ToInt32(Console.ReadLine(), 2);
Console.WriteLine(a);
Console.WriteLine("Перевод из десятичной в двоичную");
int b = Convert.ToInt32(Console.ReadLine());
string c = Convert.ToString(b, 2);
Console.WriteLine(c);
Console.WriteLine("Определение времени доставки");
int N = Convert.ToInt32(Console.ReadLine());
int M = Convert.ToInt32(Console.ReadLine());
int T = Convert.ToInt32(Console.ReadLine());
int hous = ((M + T) / 60) + N;
int minutos = (M + T) % 60;
if (hous > 23 )
{
    hous -= 24;
    Console.WriteLine($"{hous}:{minutos}");
} else 
    Console.WriteLine($"{hous}:{minutos}");

