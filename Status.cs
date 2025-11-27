using System;

namespace Mini_Battle; 

public class Status // Skriver ut statusen under och efter striden
{
public static void PrintStatus (Character player, Character opponent, bool final = false)
{
    if (final)
    {
        Console.WriteLine("------------Game Over------------");
        Console.WriteLine("-----------Final Score-----------");

    }
    else
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("----------Current status---------"); 
    }
    Console.WriteLine($"{player.Name}: {Math.Max(player.CurrentHp, 0):F2} HP {Math.Max(player.CurrentMana, 0):F2} Mana");
    Console.WriteLine($"{opponent.Name}: {Math.Max(opponent.CurrentHp, 0):F2} HP {Math.Max(opponent.CurrentMana, 0):F2} Mana");

    if (!final)
    {
        Console.WriteLine("---------------------------------\n");
    }
}
}
