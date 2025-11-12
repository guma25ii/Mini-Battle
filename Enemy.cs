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
    override public void Heal() // Tärningen avgör även här hur mycket man ska heala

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
    override public void TakeDamage(double damage) // Ragemode aktiveras här i.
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
            Console.WriteLine($"Great success! {Name} has been defeated");
        }
        else
        {
            Console.WriteLine($"{Name} was attacked and took {damage:F2} points.");

            if (justActivatedRage)
            {
                Console.WriteLine($"{Name} activated RAGE MODE, damage increased by 50%!");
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
