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
                default:
                    Console.WriteLine(BattleMessages.PlayerWrongChoice());
                    break;

            }

        } 
    }
}
