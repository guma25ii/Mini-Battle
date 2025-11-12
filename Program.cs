using System.Runtime.InteropServices;
using Mini_Battle;

Console.WriteLine("Character name?");
string? input = Console.ReadLine();
string character = string.IsNullOrWhiteSpace(input) ? "Unknown Hero" : input;

Character player = new Player(character);
Character enemy = new Enemy("Public Enemy Nr 1");

while (player.CurrentHp > 0 && enemy.CurrentHp > 0)
{
    player.TakeTurn(enemy);
    if (enemy.CurrentHp <= 0)    
        break;
    enemy.TakeTurn(player);
    if (player.CurrentHp <= 0)
        break;
    PrintStatus(player, enemy);

}
PrintStatus(player, enemy, final: true);



static void PrintStatus (Character player, Character enemy, bool final = false)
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
    Console.WriteLine($"{player.Name}: {Math.Max(player.CurrentHp, 0):F2} HP");
    Console.WriteLine($"{enemy.Name}: {Math.Max(enemy.CurrentHp, 0):F2} HP");

    if (!final)
    {
        Console.WriteLine("---------------------------------\n");
    }
}


