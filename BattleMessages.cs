using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

namespace Mini_Battle;

public static class BattleMessages // Meddelanden som skrivs ut beroende på vad som sker t ex man tar skada eller dör.
{
    public static string GetDamageMessage(string name, double damage)
    {
        string[] damageMessages = {
            $"{name} got smacked and took {damage:F2} points — even their ancestors felt it!",
            $"{name} was hit so hard they briefly reconsidered their life choices. ({damage:F2} damage)",
            $"{name} took {damage:F2} points and somehow still standing. Respect.",
            $"{name} absorbed {damage:F2} damage like a champ (sort of).",
            $"{name} got poked for {damage:F2}, is there a mosquito in da house?",
            $"{name} got hammered and woke up with a mild concussion... {damage:F2} brain cells just disappeared.",
            $"{name} was the last piggy to go to the market - {damage:F2} pork chops coming right up!",
            $"{name} Oinked one oink too much - {damage:F2} damage added to the piggy bank.",
            $"{name}'s life flashed before their eyes... {damage:F2} memories lost.",
            $"{name}... There can be only one!... or two.... or three of you?... {damage:F2} duplicates deleted.",
            $"{name} - Smurfs!?... where!? {damage:F2} smurfs seen... somewhere...?",
            $"{name} - Steve!? are you there, Steve? {damage:F2} Steves not found.",
            $"{name} - Now I'm pissed... or at least a little bit upset {damage:F2} damage taken.",
            $"{name} suffered a papercut of doom {damage:F2} points of painfully devastating, tearing damage!",
            $"{name} was slapped and took {damage:F2} damage... mostly emotionally.",
            $"{name} was punched and took {damage:F2} points to their ego."


        };

        return damageMessages[Dice.rnd.Next(damageMessages.Length)];
    }
    public static string GetDeathMessage(string name)
    {
        string[] deathMessages =
        {
         $"{name} sleeps with the fishes... or maybe they're crying in a corner... I don't know. Either way, they lost.",
         $"{name} now knows what it's like to be un-alived.",
         $"{name} decided life was overrated and took a permanent nap.",
         $"{name} cowardly ran away... straight into death.",
         $"{name} cried 'I want my mommy' and vanished into the horizon.",
         $"{name} hit 0 HP? Huh... that's what it feels like... and dies.",
         $"{name} tripped over a branch and died... that's just so sad...",
         $"{name} ceased to exist. Poof!"
        };
        return deathMessages [Dice.rnd.Next(deathMessages.Length)];
    }
    public static string GetRageModeMessage(string name)
    {
        return $"That can't be good... {name} just activated RAGE MODE! Damage increased by 50%!";
    }
    public static string GetSuperMegaAwesomeHit(string name)
    {
        
        return $"{name} unleashed their super-mega-awesome-hit! and sent their opponent into orbit";
    }
    public static string PlayerChoice()
    {
        return "Choose [a] to attack, [h] to heal, [m] to use ManaPotion, [e] for elements menu";
    }
    public static string PlayerWrongChoice()
    {
        return "Gawddamit! Wrong choice, press [a], [h], [m] or [e]...";
    }
    public static string MaxHeal(string name)
    {
        return $"{name}: Tried to heal but it is already full. Nice try, cheater!";
    }
    public static string HealSuccess(string name, double amount)
    {
        return $"{name}: Ahhh, that feels so good! Healed for {amount:F2} points.";
    }
    public static string UsedManaPotion(string name, double manaPotion)
    {
        return $"{name} uuhhhh gooddie gooddie! Mana restored by {manaPotion}";
    }
    public static string ToMuchMana(string name)
    {
        return $"{name} tried to get drunk but ended up just being full on mana!";
    }
}
