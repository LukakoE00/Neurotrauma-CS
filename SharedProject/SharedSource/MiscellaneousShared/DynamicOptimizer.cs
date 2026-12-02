using static System.Math;


namespace Neurotrauma
{
    /// <summary>
    /// Optimizes the Neurotrauma update loop by identifying humans that are low priority.
    /// </summary>
    public static class DynamicOptimizer
    {
        private static Dictionary<string, Action<NTHuman, Character>> Optimizations = new();

        public static void AddOptimization(string OptimizationName, Action<NTHuman, Character> Optimization)
        {
            Optimizations[OptimizationName] =
            (Human, Character) => 
            {
                try
                {
                    Optimization.Invoke(Human, Character);
                }
                catch 
                {
                    HF.PrintError($"Dynamic Optimizer, Optimization [{OptimizationName}] : Failed to invoke! ");
                }
            };
        }

        /// <summary>
        /// Adds the built in optimzations for reducing NTHuman updates
        /// </summary>
        public static void AddOptimizations()
        {
            AddOptimization("Optimization_FarAwaySub", (Human, Character) => {

                const double MaxDistance = 1000;

                // Don't do this on a pvp gamemode, too much too worry about.
                if (GameMain.GameSession?.GameMode?.preset == GameModePreset.PvP)
                {
                    return;
                }

                // Optimize enemies far away in a sub
                if (Character.IsHostileToPlayerTeam && Character.IsBot)
                {
                    bool FarEnough = true;
                    foreach (Submarine sub in Submarine.MainSubs)
                    {
                        if (Abs((Character.Submarine.WorldPosition - sub.WorldPosition).Length()) < MaxDistance)
                        {
                            FarEnough = false;
                        }
                    }

                    if (FarEnough)
                    {
                        Human.UpdatePriority = NTHuman.NTHumanPriority.LOW;
                        NTC.SetTag(Character, "Optimize_Sub");
                    }
                }

            });

            AddOptimization("Optimization_Outpost", (Human, Character) => {

                // Outpost check
                if (Character.IsBot)
                {

                }

            });
        }

        // Reasons to reduce update time on NTHumans
        // 1. Enemy npc in far away sub (No need to update humans if you'll likley never see them)
        // 2. Npc's at outpost (self explanatory)
        // 3. 

        public static void OptimizeHuman(NTHuman Human)
        {
            foreach (KeyValuePair<string,Action<NTHuman,Character>> kvp in Optimizations)
            {
                kvp.Value.Invoke(Human,Human.Human);
            }
        }

        public static void OptimizeHumans()
        {
            foreach (KeyValuePair<Character,NTHuman> kvp in NTHuman.NTHumans)
            {
                OptimizeHuman(kvp.Value);
            }
        }

    }
}