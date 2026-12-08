using Barotrauma;
using Barotrauma.LuaCs.Compatibility;
using MonoMod.RuntimeDetour;
using static Neurotrauma.NTAfflictions;
using static Neurotrauma.NTAfflictions.NTSymptoms;

namespace Neurotrauma;

public partial class NTHuman
{
    // ========== Tags  ==========

    public class CharacterTags
    {
        public Dictionary<string, float> Tags = new();

        public void SetTag(string Prefix, string TagID, float Amount = 1)
        {
            Tags[Prefix + "_" + TagID] = Amount;
        }

        public void SetTagsByPrefix(string Prefix, float Amount)
        {
            foreach (KeyValuePair<string, float> Pair in Tags) // Why is this read only?????
            {
                if (Pair.Key.StartsWith(Prefix))
                {
                    Tags[Pair.Key] = Amount;
                }
            }
        }

        public void SetTagsByTagID(string TagID, float Amount)
        {
            foreach (KeyValuePair<string, float> Pair in Tags)
            {
                if (Pair.Key.EndsWith(TagID))
                {
                    Tags[Pair.Key] = Amount;
                }
            }
        }

        public void RemoveTag(string Prefix, string TagID)
        {
            if (!HasTag(Prefix, TagID)) return;
            Tags.Remove(Prefix + "_" + TagID);
        }

        public bool HasTag(string Prefix, string TagID)
        {
            return Tags.ContainsKey(Prefix + "_" + TagID);
        }

        public float GetTag(string Prefix, string TagID)
        {
            if (!HasTag(Prefix, TagID)) return 1;
            return Tags[Prefix + "_" + TagID];
        }
    }
}