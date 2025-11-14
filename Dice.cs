using System;

namespace Mini_Battle;

public static class Dice

{
    public static readonly Random rnd = new Random();
    public static double Roll()
    {
        double dice = rnd.Next(1, 7);
        double multiplier;
        switch (dice)
        {
            case 1:
                multiplier = 1.00;
                break;
            case 2:
                multiplier = 1.05;
                break;
            case 3:
                multiplier = 1.10;
                break;
            case 4:
                multiplier = 1.15;
                break;
            case 5:
                multiplier = 1.20;
                break;
            case 6:
                multiplier = 1.25;
                break;
            default:
                multiplier = 1.00;
                break;
        }
        return multiplier;
    }
    public static bool LuckyShot(int percent) // Används till Bossens super mega awesome hit
    {
        return  rnd.Next(1, 101) <= percent;
    }
}
