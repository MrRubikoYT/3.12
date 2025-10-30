using System.Data;

class Program
{
    public static void Main()
    {
        DateTime now = DateTime.Now;
        Console.WriteLine("сегодня " + now);
        DateTime endOfYear = new DateTime(now.Year, 12, 31);
        int x = (endOfYear - now).Days;
        Console.WriteLine("кол-во дней до конца года "+ x);
    }
}