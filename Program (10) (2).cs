/*
void num_name(int n,string message)
{
    int i;
    for (i = 1; i <= n; i = i + 1)
    {
        Console.WriteLine($"{message}");
    }
}
num_name(5, "Happy Tuesday!");
*/
//////////////////////////////////////////////
/*
void payment(int values, int months)
{
    double interests;
    if ((months <= 1) && (months <= 3))
    {
        interests = 0.0;
    }
    else if ((months >= 4) && (months <= 6))
    {
        interests = 0.5 * values / 100;
    }
    else if ((months >= 7) && (months <= 12))
    {
        interests = 0.75 * values / 100;
    }
    else
    {
        interests = 0.25 * values / 100;
    }
    Console.WriteLine($"{months} months with {(values + months * interests) / months} per month");
    Console.WriteLine($"with interests {interests}");
}
payment(04323, 12);
*/
/////////////////////////////////////////
/*
int[] a = { 1, 2, 3, 4 };
int i;
for (i=0;i<=a.Length-1;i=i+1)
{
    Console.WriteLine($"a[{i}] = {a[i]}");
}
*/
////////////////////////////////
/*
int[] b = new int[10];
int i, n;
n = 10;
for (i=1;i<=n;i=i+1)
{
    Console.Write($"Enter the integer number ({i}): ");
    b[i - 1] = Convert.ToInt32(Console.ReadLine());
}
double mean, sd, x;
mean = b.Sum() / b.Length;
x = 0.0;
for (i=0;i<n;i=i+1)
{
    x = x + Math.Pow(b[i] - mean, 2.0);
}
sd = Math.Sqrt(x / b.Length);
Console.WriteLine($"mean = {mean:F3}, SD = {sd:F3}");
*/
//////////////////////////////////
/*
string[] lise = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
Console.WriteLine("One week constains");
foreach (string i in lise)
{
    Console.WriteLine("hello");
}
*/
/////////////////////////////

int[] a = new int[20];
int i;
for (i = 0; i<a.Length;i=i+1)
{
    a[i] = i * 5;
    Console.WriteLine($"a[{i}]={a[i]}");
}