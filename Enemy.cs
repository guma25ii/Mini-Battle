using System;
using System.Threading;
namespace Mini_Battle;

public class Enemy : Character
{
    private bool isRageModeActivated = false;
    public Enemy(string name) : base(name, maxHp: 120, currentHp: 90)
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
    override public void TakeDamage(double damage) // Ragemode aktiveras 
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
            Console.WriteLine(BattleMessages.GetDeathMessage(Name));

        }
        else
        {
            Console.WriteLine(BattleMessages.GetDamageMessage(Name, damage));

            if (justActivatedRage)
            {
                Console.WriteLine(BattleMessages.GetRageModeMessage(Name));
                
            }
        }
    }
    public override void TakeTurn(Character target) // Enemy kommer heala oftare ju lägre HP den har
    {
        double healChance = (1 - (CurrentHp / MaxHp)) * 100;
        int turn = Dice.rnd.Next(1,101);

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
