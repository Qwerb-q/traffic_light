using System;
using System.Threading;

class Trafficlight
{
    enum LightColor
    {
        Green, Yellow, Red, YellowRed
    }
    static void Main()
    {
        System.Text.Encoding uTF8 = System.Text.Encoding.UTF8;
        Console.OutputEncoding = uTF8;
        Console.WriteLine("🚦Светофор начинает работу!!!🚦");
        Console.ReadKey();
        Console.Clear();
        LightColor currentcolor = LightColor.Red;
        while (true)
        {
            ShowLight(currentcolor);

            int delay = GetDelayForColor(currentcolor);
            Thread.Sleep(delay);

            currentcolor = GetNextColor(currentcolor);
        }
    }

    private static int GetDelayForColor(LightColor currentcolor)
    {
        switch (currentcolor) { 
        case LightColor.Red: return 4000;
        case LightColor.YellowRed: return 2000;
        case LightColor.Green: return 3000;
        case LightColor.Yellow: return 2000;
                default: return 2000;
        }
    }

    private static LightColor GetNextColor(LightColor currentcolor)
    {
        switch (currentcolor)
        {
            case LightColor.Red:
                return LightColor.YellowRed;
            case LightColor.YellowRed:
                return LightColor.Green;
            case LightColor.Green:
                return LightColor.Yellow;
            case LightColor.Yellow:
                return LightColor.Red;
            default: return LightColor.Red;
        }
    }

    static void ShowLight(LightColor color)
    {
        Console.Clear();
        Console.WriteLine("===СВЕТОФОР===");
        Console.WriteLine();
        switch (color) {
            case LightColor.Red :
                Console.WriteLine("🔴 КРАСНЫЙ - СТОП!");
                Console.WriteLine("⚫ Желтый");
                Console.WriteLine("⚫ Зеленый");
                break;
            case LightColor.YellowRed : 
                Console.WriteLine("🔴 КРАСНЫЙ");
                Console.WriteLine("🟡 ЖЕЛТЫЙ - ПРИГОТОВИТЬСЯ!");
                Console.WriteLine("⚫ Зеленый");
                break;
            case LightColor.Green :
                Console.WriteLine("⚫ Красный");
                Console.WriteLine("⚫ Желтый");
                Console.WriteLine("🟢 ЗЕЛЕНЫЙ - МОЖНО ЕХАТЬ!");
                break;
            case LightColor.Yellow :
                Console.WriteLine("⚫ Красный");
                Console.WriteLine("🟡 ЖЕЛТЫЙ - ВНИМАНИЕ!");
                Console.WriteLine("⚫ Зеленый");
                break;
        }
        Console.WriteLine();
    }
}