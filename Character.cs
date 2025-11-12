using System;

namespace Mini_Battle;

abstract public class Character
{
    public string Name { get; set; }
    public double CurrentHp { get; protected set; } = 70;
    public double MaxHp { get; protected set; }
    public double AttackPower { get; private set; } = 8;
    public double HealPower { get; private set; } = 5;

    public Character(string name, double maxHp)
    {
        this.Name = name;
        this.MaxHp = maxHp;
    }
    abstract public void Attack(Character target);
    abstract public void Heal();
    abstract public void TakeDamage(double damage);
    abstract public void TakeTurn(Character target);
}
