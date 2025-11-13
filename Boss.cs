using System;

namespace Mini_Battle;

public class Boss : Character // Boss har mer liv, starkare attackpower, och starkare healpower än enemy
{
    private bool usedMegaHit = false;
    public Boss(string name) : base(name, maxHp: 150, currentHp: 65, attackPower: 10, healPower: 8)
    {

    }
    
    override public void Attack(Character target) // Lagt till en megahit som bossen kan göra med liten chans
    {

        double damage = AttackPower * Dice.Roll();
        if (!usedMegaHit && Dice.LuckyShot(5))
        {
            usedMegaHit = true;
            damage *= 3;
            Console.WriteLine($"{Name} unleashed their super-mega-awesome-hit! {target.Name} was smacked into oblivion!");
        }
        target.TakeDamage(damage);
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
        
        double attackChance = (1 - (CurrentHp / MaxHp)) * 100;
        int turn = Dice.rnd.Next(1,101);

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
