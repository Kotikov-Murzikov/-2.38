
Console.Write("Введите первое число: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число: ");
double y = Convert.ToDouble(Console.ReadLine());

double u;
u = x + y;
double e = Math.Round(u, 2);
double t;
t = x - y;
double p = Math.Round(t, 2);
double o;
o = x * y;
double q = Math.Round(o, 2);
double r;
r = x / y;
double z = Math.Round(r, 2);
double m;
m = (x + y)/2;
double n = Math.Round(m, 2);

Console.WriteLine($"{x}+{y}={e} {x}-{y}={p} {x}*{y}={q} {x}/{y}={z} ({x}+{y})/2={n}");