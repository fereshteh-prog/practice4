using System.ComponentModel.DataAnnotations;

Console.Clear();
System.Console.Write("number1/3: ");
var number1 = Convert.ToInt32(Console.ReadLine());
System.Console.Write("number2/3: ");
var number2 = Convert.ToInt32(Console.ReadLine());
System.Console.Write("number3/3: ");
var number3 = Convert.ToInt32(Console.ReadLine());
Console.ForegroundColor=ConsoleColor.Green;
int Max = number1;
if(number2>= Max)
{
    Max=number2;
}
if(number3>=Max)
{
    Max=number3;
}
Console.Beep(100,1000);
Console.Beep(100,2000);
Console.WriteLine("biggest number is: " +Max);
