namespace Mini_Battle;

public static class BattleMessages
{
    public static string GetDamageMessage(string name, double damage)
    {
        string[] messages = {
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
            $"{name} was slapped and took {damage:F2} damage... mostly emotionally",
            $"{name} was punched and took {damage:F2} points to their ego."


        };

        return messages[Dice.rnd.Next(messages.Length)];
    }
}
