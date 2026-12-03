// Disable the Hook warning
#pragma warning disable CS0618

namespace Neurotrauma
{
    public static partial class NTCommands
    {


        // Example commands: https://github.com/FakeFishGames/Barotrauma/blob/f2e2ea89722f4a53345fa8354bdb3d28ffe3689b/Barotrauma/BarotraumaServer/ServerSource/DebugConsole.cs#L969
        public static void AddCommands()
        {
            DebugConsole.commands.Add(new DebugConsole.Command("PrintNTHumans", "PrintNTHumans: Displays all registered NTHumans.", (string[] args) =>
            {
                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");
                HF.PrintUtility("Printing all NTHumans: \n");
                foreach (KeyValuePair<Character,NTHuman> kvp in NTHuman.NTHumans)
                {
                    HF.PrintUtility($"NTHuman: Character [{kvp.Key.Name}], Data [{kvp.Value}]");
                }

            }));

            DebugConsole.commands.Add(new DebugConsole.Command("PrintOptimizedNTHumans", "PrintOptimizedNTHumans: Displays all registered and optimized NTHumans.", (string[] args) =>
            {
                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");
                HF.PrintUtility("Printing all Optimized NTHumans: \n");
                foreach (KeyValuePair<Character, NTHuman> kvp in NTHuman.NTHumans)
                {
                    if (kvp.Value.UpdatePriority == NTHuman.NTHumanPriority.HIGH) continue;
                    HF.PrintUtility($"Optimized NTHuman: Character [{kvp.Key.Name}], Data [{kvp.Value}]");
                }

            }));

            DebugConsole.commands.Add(new DebugConsole.Command("PrintAfflictions", "PrintAfflictions [character_name]: Prints out all afflictions of a given character.", (string[] args) =>
            {
                string CharacterName = args[0];

                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

                NTHuman ?ntHuman = HF.NTHumanFromName(CharacterName);

                if (ntHuman == null)
                {
                    HF.PrintUtility("Character didn't exist!\n");
                }

                HF.PrintUtility($"Here are all the afflictions on {CharacterName}: \n");
                foreach (KeyValuePair<Affliction,CharacterHealth.LimbHealth> kvp in ntHuman.Human.CharacterHealth.afflictions)
                {
                    HF.PrintUtility($"{kvp.Key.Name}: Strength {kvp.Key.Strength}%");
                }

            }));

            DebugConsole.commands.Add(new DebugConsole.Command("RegisterNTHuman", "RegisterNTHuman [character_name]: Registers a given character as an NTHuman.", (string[] args) =>
            {
                string CharacterName = args[0];

                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

                Character? FetchedCharacter = HF.CharacterFromName(CharacterName);

                if (FetchedCharacter == null)
                {
                    HF.PrintUtility("Character didn't exist!\n");
                }

                NTHuman NewNTHuman = new NTHuman(FetchedCharacter);
                HF.PrintUtility($"Registered {CharacterName}! \n");

            }));

        }

    }
}