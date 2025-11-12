using System.Runtime.InteropServices;
using Mini_Battle;
Console.WriteLine("Welcome to the nightmare...hero....");
Thread.Sleep(1000);
Console.WriteLine("Choose your spectacular hero name no one will ever remember....");
Thread.Sleep(1500);
Console.WriteLine("or will you just go for Steve?...");
string? input = Console.ReadLine();
string character = string.IsNullOrWhiteSpace(input) ? "Unknown Hero" : input;
if(character.ToLower() == "steve")
{
    Console.WriteLine("...of course you did, STEVE...classic");
}
Character player = new Player(character);

Character opponent;
while(true){
    Thread.Sleep(1500);
    Console.WriteLine("Choose your opponent....");
    Thread.Sleep(1000);
    Console.WriteLine("are you a man....");
    Thread.Sleep(1000);
    Console.WriteLine("or a mouse....?");
    Thread.Sleep(1500);
    Console.WriteLine("1. Major Pain");
    Console.WriteLine("2. Bossanova");
    string choice = Console.ReadLine() ?? "";


    if (choice == "1")
    {
        opponent = new Enemy("Major Pain");
        break;
    }
    else if (choice == "2")
    {
        opponent = new Boss("Bossanova");
        break;
    }
    else
    {
        Console.WriteLine("of course you spelled something wrong...try again...");
    }
}

Console.WriteLine($"{player.Name} fights {opponent.Name} to the DEATH or whatever...");
Thread.Sleep(1500);
Console.WriteLine("The crowd goes silent...");
Thread.Sleep(1500);
Console.WriteLine("and they're gone!");
Thread.Sleep(1500);
foreach (char c in "FIGHT!")
{
    Console.Write(c);
    Thread.Sleep(800);
}
Console.WriteLine("\n");


while (player.CurrentHp > 0 && opponent.CurrentHp > 0)
{
    player.TakeTurn(opponent);
    if (opponent.CurrentHp <= 0)
        break;
    opponent.TakeTurn(player);
    if (player.CurrentHp <= 0)
        break;
    PrintStatus(player, opponent);

}
PrintStatus(player, opponent, final: true);



static void PrintStatus (Character player, Character opponent, bool final = false)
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
    Console.WriteLine($"{opponent.Name}: {Math.Max(opponent.CurrentHp, 0):F2} HP");

    if (!final)
    {
        Console.WriteLine("---------------------------------\n");
    }
}


