using System;
using System.Dynamic;

namespace Mini_Battle;

public class Elements
{
    public int Fire {get; set;}
    public int Ice { get; set; }
    public int Earth {get; set;}
    public int Wind {get; set;}
    public int Lightning {get; set;}
    public int Poison {get; set;}

    public Elements(int fire, int ice, int earth, int wind, int lightning, int poison)
    {
        this.Fire = fire;
        this.Ice = ice;
        this.Earth = earth;
        this.Wind = wind;
        this.Lightning = lightning;
        this.Poison = poison;
    }
    public double FireAttack(){
        double damage = 20;
        return damage;
        
    }
    public void IceAttack()
    {
        double damage = 20;
        Console.WriteLine($"Ball shrinkage deployed, {damage} days to see the balls again");
    }
    public void EarthAttack()
    {
        double damage = 20;
        Console.WriteLine($"You have been grounded, {damage} damage dealt");
    }
    public void WindAttack()
    {
        double damage = 20;
        Console.WriteLine($"you´ve been Blown away, {damage} damage dealt!");
    }
    public void LightningAttack()
    {
        double damage = 20;
        Console.WriteLine($"If you pee on the fence you are bound to be electrified, {damage} shockingly damage dealt");
    }
    public void PoisonAttack()
    {
        double damage = 20;
        Console.WriteLine($"The nose left the building! {damage}  smelly damage points taken");
    }

}
