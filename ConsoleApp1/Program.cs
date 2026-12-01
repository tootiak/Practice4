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
//Practice2
//Practice2
try
{
    Console.Write("Enter hours: ");
    var hours = Convert.ToDouble(Console.ReadLine());
    var salary = hours * 3.5;
    if (salary < 100)
    {
        Console.WriteLine("No Tax");
        Console.WriteLine($"The salary is {salary}");
    }
    if (100 <= salary && salary < 200)
    {
        var tax = ((salary - 100) * 5) / 100;
        var finalSalary = salary - tax;
        Console.WriteLine($"The finalsalary is {finalSalary}");
    }
    if (salary >= 200)
    {
        var tax1 = ((200 - 100) * 5) / 100;
        var tax2 = ((salary - 200) * 9) / 100;
        var finalSalary1 = salary - (tax1 + tax2);
        Console.WriteLine($"The finalsalary is {finalSalary1}");
    }
}
catch (FormatException)
{
    Console.WriteLine("Number!");
}
catch (OverflowException)
{
    Console.WriteLine("That's too much!");
}
finally
{
    Console.WriteLine("DONE!");
}
