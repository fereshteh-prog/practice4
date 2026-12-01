try
{
Console.Clear();
Console.Write("saatekar: ");
var saateKar = Convert.ToDouble(Console.ReadLine());
var hoghogheKhales =saateKar * 3.5;
var maliyat = hoghogheKhales * 0.05;
var hoghoghedaryafti = hoghogheKhales - maliyat;
Console.WriteLine(@$"hoghoghekhales: {hoghogheKhales} dollar
maliyat: {maliyat} dollar
hoghoghe daryafti: {hoghoghedaryafti} dollar");
}
catch(FormatException)
{
    Console.WriteLine("faghat adad vared konid");
}
catch(OverflowException)
{
    Console.WriteLine("in time kari sahih nist!");
}
catch
{
    Console.WriteLine("🤦‍♀️not found🤦‍♀️");
}
Console.ForegroundColor=ConsoleColor.Yellow;
finally
{
    Console.WriteLine("barname khub pish raft");
}
