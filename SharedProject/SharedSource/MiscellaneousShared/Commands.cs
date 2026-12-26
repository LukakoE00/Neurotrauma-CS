// Disable the Hook warning
#pragma warning disable CS0618

using Barotrauma.Networking;

namespace Neurotrauma
{
    public static partial class NTCommands
    {


        // Example commands: https://github.com/FakeFishGames/Barotrauma/blob/f2e2ea89722f4a53345fa8354bdb3d28ffe3689b/Barotrauma/BarotraumaServer/ServerSource/DebugConsole.cs#L969
        public static void AddCommands()
        {
            HF.AddCommand("PrintNTHumans", "PrintNTHumans: Displays all registered NTHumans.", (string[] args) =>
            {
                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");
                HF.PrintUtility("Printing all NTHumans: \n");
                string Result = "";
                foreach (KeyValuePair<Character, NTHuman> kvp in NTHuman.NTHumans)
                {
                    Result += $"NTHuman: Character [{kvp.Key.Name}], Data [{kvp.Value}]\n";
                }
                HF.PrintUtility("\n" + Result);

            });

            HF.AddCommand("PrintOptimizedNTHumans", "PrintOptimizedNTHumans: Displays all registered and optimized NTHumans.", (string[] args) =>
            {
                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");
                HF.PrintUtility("Printing all Optimized NTHumans: \n");
                string Result = "";
                foreach (KeyValuePair<Character, NTHuman> kvp in NTHuman.NTHumans)
                {
                    if (kvp.Value.UpdatePriority == NTHuman.NTHumanPriority.HIGH) continue;
                    Result += $"Optimized NTHuman: Character [{kvp.Key.Name}], Data [{kvp.Value}]\n";
                }
                HF.PrintUtility("\n" + Result);

            });

            HF.AddCommand("PrintAfflictions", "PrintAfflictions [character_name]: Prints out all afflictions of a given character.", (string[] args) =>
            {
                PrintAfflictions(args, null);
            }, () =>
            {
                return [ListHumanNames(true)];
            });
#if SERVER
            Initialization.Instance.ConsoleCommandsService.AssignOnClientRequestExecute("PrintAfflictions", (args, _, client) => PrintAfflictions(args, client));
#endif

            HF.AddCommand("PrintSymptoms", "PrintSymptoms [character_name]: Prints out all active symptoms of a given character.", (string[] args) =>
            {
                Character? FetchedCharacter = (args.Length == 0) ? null : DebugConsole.FindMatchingCharacter(args);

                if (FetchedCharacter == null)
                {
                    HF.PrintUtility("Character didn't exist!\n");
                    return;
                }

                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

                NTHuman? ntHuman = NTHuman.getNTHumanFromCharacter(FetchedCharacter);

                if (ntHuman == null)
                {
                    HF.PrintUtility("NTHuman didn't exist!\n");
                    return;
                }

                string Result = "";
                HF.PrintUtility($"Here are all the symptoms on {FetchedCharacter.Name}: \n");
                foreach (NTAfflictions.NTSymptoms.NTSymptomData s in ntHuman.GetAllSymptoms())
                {
                    Result += $"{s.Affliction.ID}{(s.Limb == LimbType.None ? "" : $" [{s.Limb}]")}: Duration {s.Duration}\n";
                }
                HF.PrintUtility("\n" + Result);

            }, () =>
            {
                return [ListHumanNames(includeMeArgument: true)];
            });

            HF.AddCommand("PrintRegisteredAfflictions", "PrintRegisteredAfflictions: Prints out all registered afflictions in the Human Update.", (string[] args) =>
            {
                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

                string Result = "";
                HF.PrintUtility($"Here are all the registered afflictions: \n");
                foreach (KeyValuePair<string, NTAfflictions.NTAfflictionPrefab> kvp in NTAfflictions.NTAfflictionsPrefabRegistry)
                {
                    Result += $"{kvp.Key}\n";
                }
                HF.PrintUtility("\n" + Result);

            });

            HF.AddCommand("PrintRegisteredItems", "PrintRegisteredItems: Prints out all registered items.", (string[] args) =>
            {
                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

                string Result = "";
                HF.PrintUtility($"Here are all the registered items: \n");
                foreach (KeyValuePair<string, string> kvp in NTItems.NTItemsModDefinerRegistry)
                {
                    Result += $"Defined by {kvp.Key}: Data {kvp.Value}\n";
                }
                HF.PrintUtility("\n" + Result);

            });

            HF.AddCommand("PrintNTMonsters", "PrintNTMonsters: Displays all registered NTMonsters.", (string[] args) =>
            {
                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");
                HF.PrintUtility("Printing all NTMonsters: \n");
                string Result = "";
                foreach (Character character in Character.CharacterList)
                {
                    if (character.IsHuman) continue;
                    Result += $"NTMonster: Character [{character.Name}], Data [{character}]\n";
                }
                HF.PrintUtility("\n" + Result);

            });

            HF.AddCommand("RegisterNTHuman", "RegisterNTHuman [character_name]: Registers a given character as an NTHuman.", (string[] args) =>
            {
                Character? FetchedCharacter = (args.Length == 0) ? null : DebugConsole.FindMatchingCharacter(args);

                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

                if (FetchedCharacter == null)
                {
                    HF.PrintUtility("Character didn't exist!\n");
                    return;
                }

                string CharacterName = FetchedCharacter.Name;

                NTHuman NewNTHuman = new NTHuman(FetchedCharacter);
                HF.PrintUtility($"Registered {CharacterName}! \n");

            }, () =>
            {
                // using character list instead here!
                return [DebugConsole.ListCharacterNames()];
            });

            HF.AddCommand("ShowNTHumanTags", "ShowNTHumanTags [character_name]: Prints out all tags on a given NTHuman.", (string[] args) =>
            {

                Character? FetchedCharacter = (args.Length == 0) ? null : DebugConsole.FindMatchingCharacter(args);

                HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

                if (FetchedCharacter == null)
                {
                    HF.PrintUtility("Character didn't exist!\n");
                    return;
                }

                NTHuman? ntHuman = NTHuman.getNTHumanFromCharacter(FetchedCharacter);

                if (ntHuman == null)
                {
                    HF.PrintUtility("NTHuman didn't exist!\n");
                }

                string Result = "";
                HF.PrintUtility($"Here are all the tags on {FetchedCharacter.Name}: \n");
                foreach (KeyValuePair<string, float> kvp in ntHuman!.Tags.Tags)
                {
                    Result += $"Tag: {kvp.Key}: Data {kvp.Value}\n";
                }
                HF.PrintUtility("\n" + Result);

            }, () =>
            {
                return [ListHumanNames()];
            });

            HF.AddCommand("SpawnHumans", "SpawnHumans [amount]: Spawns N amount of humans at the cursor.", (string[] args) =>
            {

            });

        }

        private static string[] ListHumanNames(bool includeMeArgument = false)
        {
            if (NTHuman.NTHumans == null)
            {
                return null!;
            }

            var names = new List<string>();
            if (includeMeArgument)
            {
                names.Add("/me");
            }

            names.AddRange(DebugConsole.SortSpawnedSpecies(NTHuman.NTHumans.Keys).Select(c => c.Name));

            return names.ToArray();
        }

        private static void PrintAfflictions(string[] args, Client? remoteClient)
        {
            Character? FetchedCharacter = args.Length == 0
                ? (remoteClient?.Character ?? Character.Controlled)
                : DebugConsole.FindMatchingCharacter(args, allowedRemotePlayer: remoteClient);

            if (FetchedCharacter == null)
            {
                HF.PrintUtility("Character didn't exist!\n");
                return;
            }

            string CharacterName = FetchedCharacter.Name;

            HF.PrintUtility("\n-------------------------------------------------------------------------------------------------");

            NTHuman? ntHuman = NTHuman.getNTHumanFromCharacter(FetchedCharacter);

            if (ntHuman == null)
            {
                HF.PrintUtility("NTHuman didn't exist!\n");
            }

            string Result = "";
            HF.PrintUtility($"Here are all the afflictions on {CharacterName}: \n");
            foreach (KeyValuePair<Affliction, CharacterHealth.LimbHealth> kvp in ntHuman!.Human.CharacterHealth.afflictions)
            {
                if (kvp.Key.Prefab == null)
                {
                    continue;
                }

                var affName = kvp.Key.Prefab.Name.ToString();
                if (string.IsNullOrEmpty(affName))
                {
                    affName = kvp.Key.Prefab.Identifier.ToString();
                }

                Result += $"{affName}: {kvp.Key.Strength}%\n";
            }
            HF.PrintUtility("\n" + Result);
        }

    }
}