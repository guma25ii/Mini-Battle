using System;

namespace Mini_Battle;

abstract public class Character
{
    public string Name { get; set; }
    public double MaxHp { get; protected set; }  // Protected har använts då subklasserna har egna unika värden
    public double CurrentHp { get; protected set; } // Spelarna startar ej på Maxhp då möjligheten ska finnas att öka upp till maxHp om man så vill.
    public double AttackPower { get; protected set; }
    public double HealPower { get; protected set; } 
    public double Mana {get; protected set;}
    public double MaxMana {get; protected set;}
    public double ManaPotion {get; protected set;}

    public Character(string name, double maxHp, double currentHp, double maxMana = 100, double attackPower = 8, double healPower = 5, double mana = 50, double manaPotion = 10)
    {
        this.Name = name;
        this.MaxHp = maxHp;
        this.CurrentHp = currentHp;
        this.AttackPower = attackPower;
        this.HealPower = healPower;
        this.Mana = mana;
        this.MaxMana = maxMana;
        this.ManaPotion = manaPotion;
    }
    abstract public void Attack(Character target); 

    public void Heal() // Alla klasser ärver härifrån då alla heal är lika.

    {
        double healAmount = HealPower * Dice.Roll();
        CurrentHp += healAmount;
        
        if(CurrentHp >= MaxHp)
        {
            CurrentHp = MaxHp;
            Console.WriteLine(BattleMessages.MaxHeal(Name));
        }
        else
        {
            Console.WriteLine(BattleMessages.HealSuccess(Name, healAmount));
        }  
    }


    public void UseManaPotion()
    {
        Mana += ManaPotion;
        if (Mana >= MaxMana)
        {
            Mana = MaxMana;
            Console.WriteLine(BattleMessages.ToMuchMana(Name));
        }
        else
        {
            Console.WriteLine(BattleMessages.UsedManaPotion(Name, ManaPotion));
        }
    }
    abstract public void TakeDamage(double damage); 
    abstract public void TakeTurn(Character target); 
}
