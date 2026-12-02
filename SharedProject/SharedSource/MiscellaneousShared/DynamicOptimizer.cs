// Disable the Hook warning
#pragma warning disable CS0618

namespace Neurotrauma
{
    /// <summary>
    /// Optimizes the Neurotrauma update loop by identifying humans that are low priority.
    /// </summary>
    public static class DynamicOptimizer
    {

        // Reasons to reduce update time on NTHumans
        // 1. Enemy npc in far away sub (No need to update humans if you'll likley never see them)
        // 2. Npc's at outpost (self explanatory)
        // 3. 
        public static void OptimizeHumans()
        {
            
        }

    }
}