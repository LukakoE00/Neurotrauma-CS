using Barotrauma;
using Barotrauma.LuaCs.Compatibility;
using MonoMod.RuntimeDetour;
using static Neurotrauma.NTAfflictions;
using static Neurotrauma.NTAfflictions.NTSymptoms;

namespace Neurotrauma;

public partial class NTHuman
{
    // ========== STATS    ==========

    public void UpdateStats(float deltaTime)
    {
        EventService.Call("Neurotrauma.HumanUpdate.UpdateStats", this, deltaTime);

        foreach (var i in BoolStats)
        {
            string id = i.Key;
            bool val = i.Value;

            var stat = NTStats.StatRegistry[id];

            BoolStats[id] = ((NTStats.NTStatBool)stat).UpdateFunction?.Invoke(this, deltaTime) ?? val;
        }

        foreach (var i in FloatStats)
        {
            string id = i.Key;
            float val = i.Value;

            var stat = NTStats.StatRegistry[id];

            FloatStats[id] = ((NTStats.NTStatFloat)stat).UpdateFunction?.Invoke(this, deltaTime) ?? val;
        }
    }

    public bool GetBoolStat(string StatID)
    {
        if (BoolStats.ContainsKey(StatID))
        {
            return BoolStats[StatID];
        }

        HF.PrintError($"Trying to get an unknown bool stat : {StatID}. Target character : {this.Human.DisplayName}");

        return false;
    }

    public float GetFloatStat(string StatID)
    {
        if (FloatStats.ContainsKey(StatID))
        {
            return FloatStats[StatID];
        }

        HF.PrintError($"Trying to get an unknown double stat : {StatID}. Target character : {this.Human.DisplayName}");

        return 0;
    }

    public void SetBoolStat(string StatID, bool val)
    {
        if (BoolStats.ContainsKey(StatID))
        {
            BoolStats[StatID] = val;
            return;
        }

        HF.PrintError($"Trying to set an unknown bool stat : {StatID}. Target character : {this.Human.DisplayName}");
    }

    public void SetFloatStat(string StatID, float val)
    {
        if (FloatStats.ContainsKey(StatID))
        {
            FloatStats[StatID] = val;
            return;
        }

        HF.PrintError($"Trying to set an unknown double stat : {StatID}. Target character : {this.Human.DisplayName}");
    }
}