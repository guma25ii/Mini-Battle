using System;

namespace Mini_Battle;

public class Enemy : Character
{
    private bool isRageModeActivated = false;
    public Enemy(string name) : base(name, maxHp: 80)
    {


    }
    override public void Attack(Character target) // Tar tärningens kast och räknar ut vad skadan blir, är RageMode aktiverad blir det större skada
    {
        double damage = AttackPower * Dice.Roll();

        if (isRageModeActivated)
        {
            damage *= 1.5;
        }
        target.TakeDamage(damage);
    }
    override public void TakeDamage(double damage) // Ragemode aktiveras här
    {
        CurrentHp -= damage;
        bool justActivatedRage = false;
        if (!isRageModeActivated && CurrentHp <= MaxHp / 2)
        {
            isRageModeActivated = true;
            justActivatedRage = true;
        }
        if (CurrentHp <= 0)
        {
            Console.WriteLine("Oh, you actually won? Really? Okay... didn’t see that one coming");
            Thread.Sleep(800);
            Console.WriteLine($"{Name} has been defeated by the heroic wannabe.");

        }
        else
        {
            Console.WriteLine($"{Name} was slapped and took {damage:F2} points... mostly emotionally");

            if (justActivatedRage)
            {
                Console.WriteLine($"That can't be good... {Name} just activated RAGE MODE! Damage increased by 50%!");
            }
        }
    }
    public override void TakeTurn(Character target) // Enemy kommer heala oftare ju lägre HP den har
    {
        Random rnd = new Random();
        double healChance = (1 - (CurrentHp / MaxHp)) * 100;
        int turn = rnd.Next(1, 101);

        if (turn <= healChance && CurrentHp < MaxHp)
        {
            Heal();
        }
        else
        {
            Attack(target);
        }
    }
}
