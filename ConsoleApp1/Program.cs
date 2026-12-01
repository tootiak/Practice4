//Tootia
//Practice1
Console.Clear();
try
{
    Console.Write("Enter number1 :");
    var number1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter number2 :");
    var number2 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter number3 :");
    var number3 = Convert.ToInt32(Console.ReadLine());
    if (number1 >= number2 && number1 >= number3)
    {
        Console.WriteLine($"{number1}");
    }
    if (number2 > number1 && number2 >= number3)
    {
        Console.WriteLine($"{number2}");
    }
    if (number3 > number1 && number3 > number2)
    {
        Console.WriteLine($"{number3}");
    }
}
catch (FormatException)
{
    Console.WriteLine("numbers,duh!");
}
catch (OverflowException)
{
    Console.WriteLine("It's too much!");
}
finally
{
    Console.WriteLine("DONE!");
}
