// mohasebeye hoghoghe afrad be sorate maliyat pelekani

Console.Clear();
Console.Write("saatekar: ");
var saateKar = Convert.ToDouble(Console.ReadLine());
var hoghogheKhales =saateKar * 3.5;
var maliyat = hoghogheKhales * 0.05;
var hoghoghedaryafti = hoghogheKhales - maliyat;
Console.WriteLine(@$"hoghoghekhales: {hoghogheKhales} dollar
maliyat: {maliyat} dollar
hoghoghe daryafti: {hoghoghedaryafti} dollar");
Console.ForegroundColor=ConsoleColor.Yellow;
if(hoghogheKhales<=100 )
    {
        maliyat=0;
    }
if(hoghogheKhales<200 )
    {
        maliyat =0.05;
    }
    if(hoghogheKhales>200 )
    {
        maliyat=0.09;
    }

