using System;

namespace Mini_Battle;

public class Player : Character
{
    public Player(string name) : base(name, maxHp: 100)
    {

    }
    override public void Attack(Character target)
    {
        double damage = AttackPower * Dice.Roll();
        target.TakeDamage(damage);
    }
    override public void Heal() 

    {
        double healAmount = HealPower * Dice.Roll();
        CurrentHp += healAmount;
        
        if(CurrentHp >= MaxHp)
        {
            CurrentHp = MaxHp;
            Console.WriteLine($"{Name} Maximum HP reached");
        }
        else
        {
            
            Console.WriteLine($"{Name} Healed for {healAmount:F2} points");
        }   
    }
    override public void TakeDamage(double damage)
    {
        CurrentHp -= damage;
        
            if (CurrentHp <= 0)
            {
                Console.WriteLine($"{Name} has been defeated....Looooooser");
            }
            else
            {
                Console.WriteLine($"{Name} was attacked and took {damage:F2} points.");
            }
    }
        override public void TakeTurn(Character target)
    {
        while(true){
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
                Console.WriteLine("Wrong choice, press [a] or [h]");

            }
        }
         
    }
}
