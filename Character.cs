using System;

namespace Mini_Battle;

abstract public class Character
{
    public string Name { get; set; }
    public double CurrentHp { get; set; } = 50;
    public double MaxHp { get; set; } = 100;
    public double AttackPower { get; set; } = 8;
    public double HealPower { get; set; } = 5;
    
    public Character(string name)
    {
        this.Name = name;
    }
    abstract public void Attack(Character target);
    abstract public void Heal();
    abstract public void TakeDamage(double damage);
    abstract public void TakeTurn(Character target);
}
