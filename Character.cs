using System;

namespace Mini_Battle;

abstract public class Character
{
    public string Name { get; set; }
    public double MaxHp { get; protected set; }
    public double CurrentHp { get; protected set; }
    public double AttackPower { get; protected set; }
    public double HealPower { get; protected set; } 

    public Character(string name, double maxHp, double currentHp = 70,  double attackPower = 8, double healPower = 5)
    {
        this.Name = name;
        this.MaxHp = maxHp;
        this.CurrentHp = currentHp;
        this.AttackPower = attackPower;
        this.HealPower = healPower;
    }
        virtual public void Attack(Character target) // Boss och Player klassen attackerar på samma sätt, Enemy kör override då den har Rage Mode
    {
        double damage = AttackPower * Dice.Roll();
        target.TakeDamage(damage);
    }
    public void Heal() // Alla klasser ärver härifrån då alla heal är lika.
    {
        double healAmount = HealPower * Dice.Roll();
        CurrentHp += healAmount;
        
        if(CurrentHp >= MaxHp)
        {
            CurrentHp = MaxHp;
            Console.WriteLine($"{Name}: Maximum HP reached, cheater!");
        }
        else
        {
            Console.WriteLine($"Ahhh, that feels so good! {Name} healed for {healAmount:F2} points.");
        }  
    }
    abstract public void TakeDamage(double damage);
    abstract public void TakeTurn(Character target);
}
