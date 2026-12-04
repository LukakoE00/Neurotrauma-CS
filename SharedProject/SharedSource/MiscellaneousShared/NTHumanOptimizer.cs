using static System.Math;


namespace Neurotrauma
{
    /// <summary>
    /// Optimizes the Neurotrauma update loop by identifying humans that are low priority.
    /// Currently it identifies:
    /// 1. Far away subs, with bots that do not need critical updates.
    /// 2. Outpost bots, which can do with minimal updates.
    /// 
    /// TODO, currently, updates completely stop when optimized, until the LOW priority is hit. Only problem is that the missing time is not accounted for in the delta time.
    /// FIX!!!
    /// </summary>
    public static class NTHumanOptimizer
    {
        private static Dictionary<string, Func<NTHuman, Character, bool>> Optimizations = new();

        public static void AddOptimization(string OptimizationName, Func<NTHuman, Character, bool> Optimization)
        {
            Optimizations[OptimizationName] =
            (Human, Character) => 
            {
                try
                {
                   return Optimization.Invoke(Human, Character);
                }
                catch 
                {
                    HF.PrintError($"NTHuman Optimizer, Optimization [{OptimizationName}] : Failed to invoke optimization! ");
                    return false;
                }
            };
        }

        /// <summary>
        /// Adds the built in optimzations for reducing NTHuman updates
        /// </summary>
        public static void AddOptimizations()
        {
            AddOptimization("Optimization_FarAwaySub", (Human, Character) => {

                if (Character == null || Human == null)
                {
                    NTC.RemoveTag(Character, "Optimize_Sub");
                    return false;
                }

                const double MaxDistance = 1000;

                // Don't do this on a pvp gamemode, too much too worry about.
                if (GameMain.GameSession?.GameMode?.preset == GameModePreset.PvP)
                {
                    NTC.RemoveTag(Character, "Optimize_Sub");
                    return false;
                }

                // Optimize enemies far away in a sub
                if (Character.IsHostileToPlayerTeam && Character.IsBot)
                {
                    if (Character.Submarine == null)
                    {
                        NTC.RemoveTag(Character, "Optimize_Sub");
                        return false;
                    }

                    bool FarEnough = true;
                    foreach (Submarine sub in Submarine.MainSubs)
                    {
                        if (sub == null) continue;

                        if (Abs((Character.Submarine.WorldPosition - sub.WorldPosition).Length()) < MaxDistance)
                        {
                            FarEnough = false;
                        }
                    }

                    if (FarEnough)
                    {
                        Human.UpdatePriority = NTHuman.NTHumanPriority.LOW;
                        NTC.SetTag(Character, "Optimize_Sub");
                        return true;
                    }
                }

                NTC.RemoveTag(Character, "Optimize_Sub");
                return false;

            });

            AddOptimization("Optimization_Outpost", (Human, Character) => {

                // Outpost check
                if (Character.IsBot && Character.SpawnedByOutpostGenerator)
                {
                    Human.UpdatePriority = NTHuman.NTHumanPriority.LOW;
                    NTC.SetTag(Character, "Optimize_Outpost");
                    return true;
                }
                else
                {
                    NTC.RemoveTag(Character, "Optimize_Outpost");
                    return false;
                }

            });
        }

        // Reasons to reduce update time on NTHumans
        // 1. Enemy npc in far away sub (No need to update humans if you'll likley never see them)
        // 2. Npc's at outpost (self explanatory)
        // 3. 

        public static void OptimizeHuman(NTHuman Human)
        {
            bool Optimized = false;

            foreach (KeyValuePair<string, Func<NTHuman, Character, bool>> kvp in Optimizations)
            {
                bool WasOptimized = kvp.Value.Invoke(Human,Human.Human);
                if (WasOptimized)
                {
                    Optimized = WasOptimized;
                }
            }

            if (!Optimized)
            {
                Human.UpdatePriority = NTHuman.NTHumanPriority.HIGH;
            }
        }

        // Iterates over all humans and checks if they are valid for optimization.
        public static void OptimizeHumans()
        {
            int TenSeconds = 10000;

            HF.Wait(OptimizeHumans, TenSeconds);

            // If game paused we just skip
            if ((!HF.InGame()) || HF.GameIsPaused()) return;
            
            if (!NTConfig.Get("NT_identifyLowPriorityHumans", true))
            {
                foreach (KeyValuePair<Character, NTHuman> kvp in NTHuman.NTHumans)
                {
                    kvp.Value.UpdatePriority = NTHuman.NTHumanPriority.HIGH;
                    NTC.RemoveTag(kvp.Key, "Optimize_Sub");
                    NTC.RemoveTag(kvp.Key, "Optimize_Outpost");
                }

                return;
            }

            foreach (KeyValuePair<Character,NTHuman> kvp in NTHuman.NTHumans)
            {
                OptimizeHuman(kvp.Value);
            }

        }

    }
}