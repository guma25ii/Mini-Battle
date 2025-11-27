using System;
using System.Runtime;

namespace Mini_Battle;

public class Player : Character
{
    public Player(string name) : base(name, maxHp: 100, currentHp: 70)
    {

    }
    override public void Attack(Character target) 
    {
        double damage = AttackPower * Dice.Roll();
        target.TakeDamage(damage); 
    }
    override public void TakeDamage(double damage) // Olika meddelanden skrivs ut beroende på om man bara tar skada eller dör
    {
        CurrentHp -= damage;
        
            if (CurrentHp <= 0)
            {
                Console.WriteLine(BattleMessages.GetDeathMessage(Name));
            }
            else
            {
                Console.WriteLine(BattleMessages.GetDamageMessage(Name, damage));
            }
    }
    override public void TakeTurn(Character target) // Spelaren får välja attack eller heal alternativ

        {
        while(true)
        {
            Console.WriteLine(BattleMessages.PlayerChoice());
            string choice = (Console.ReadLine() ?? "").Trim().ToLower();
            switch (choice)
            {
                case "a":
                    Attack(target);
                    break;
                case "h":
                    Heal();
                    break;
                case "m":
                    UseManaPotion();
                    break;
                case "e":
                   Console.WriteLine("Element meny inte implementerad än.");
                    break;
                default:
                    Console.WriteLine(BattleMessages.PlayerWrongChoice());
                    break;

            }

        } 
    }

public void ElementAttack(Character target)
    {
        Console.WriteLine("Välj vilket element du vill använda dig av: [F]ire, [I]ce, [E]arth, [W]ind, [L]ightning, [P]oison");
        string choice = (Console.ReadLine() ?? "").Trim().ToLower();
        switch (choice)
        {
            case "f":
            double damage = Elements.FireAttack();
            target.TakeDamage(damage);
            Console.WriteLine($"Feel the Buuuurn, {Name} damage dealt");
            
                break;
        }
    }


}
