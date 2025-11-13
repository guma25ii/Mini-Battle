using System;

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
    override public void TakeDamage(double damage)
    {
        CurrentHp -= damage;
        
            if (CurrentHp <= 0)
            {
                Console.WriteLine($"{Name} sleeps with the fishes... or maybe they're crying in a corner... I don't know. Either way, he lost.");
            }
            else
            {
                Console.WriteLine($"{Name} got smacked and took {damage:F2} points so even their ancestors could feel the devastating pain.");
            }
    }
        override public void TakeTurn(Character target)
        {
        while(true)
        {
            Console.WriteLine("Choose [a] to attack or [h] to heal");
            string choice = (Console.ReadLine() ?? "").Trim().ToLower();
            if (choice == "a") 
            {
                Attack(target);
                break;
            }
            else if (choice == "h")
            {
                Heal();
                break;
            }
            else
            {
                Console.WriteLine("Really? Wrong choice, press [a] or [h]...");

            }
        } 
    }
}
