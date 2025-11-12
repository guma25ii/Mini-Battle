using System;

namespace Mini_Battle;

public class Boss : Character // Boss har mer liv, starkare attackpower, och starkare healpower än enemy
{
    public Boss(string name) : base(name, maxHp: 150, currentHp: 60, attackPower: 10, healPower: 8)
    {

    }
    override public void TakeDamage(double damage) 
    {
        CurrentHp -= damage;

        if (CurrentHp <= 0)
        {
            Console.WriteLine($"You actually did it! The Evil Bossman {Name} has been *un-alived* — the world probably owes you lunch or at least a hot dog.");

        }
        else
        {
            Console.WriteLine($"{Name} was punched and took {damage:F2} points to their ego.");
        }
    }
    public override void TakeTurn(Character target) // Boss attackerar oftaste vid lägre HP 
    {
        Random rnd = new Random();
        double attackChance = (1 - (CurrentHp / MaxHp)) * 100;
        int turn = rnd.Next(1, 101);

        if (turn <= attackChance || CurrentHp == MaxHp)
        {
            Attack(target);
        }
        else
        {
            Heal();
        }
    }
}
