using Barotrauma;
using Barotrauma.LuaCs.Compatibility;
using MonoMod.RuntimeDetour;
using static Neurotrauma.NTAfflictions;
using static Neurotrauma.NTAfflictions.NTSymptoms;

namespace Neurotrauma;

public partial class NTHuman
{
    // How often should we update this human?
    public enum NTHumanPriority
    {
        LOW,
        MEDIUM,
        HIGH
    }

    public AfflictionPriority UpdatePriorityToAffliction()
    {
        return (AfflictionPriority) UpdatePriority;
    }

    public static Dictionary<Character, NTHuman> NTHumans = new Dictionary<Character, NTHuman>();
    public static Dictionary<Character, NTHuman> DeadNTHumans = new Dictionary<Character, NTHuman>();

    // TODO: We might want to get our own ?
    private static IEventService EventService = LuaCsSetup.Instance.EventService;

    public Dictionary<String, bool> BoolStats { get; private set; }
    public Dictionary<String, float> FloatStats { get; private set; }

    public Dictionary<String, int> AffDelay {  get; private set; }

    public Character Human {  get; private set; }

    public CharacterTags Tags { get; private set; }

    public NTHumanPriority UpdatePriority { get; set; } = NTHumanPriority.HIGH;

    public NTHuman(Character Human)
    {
        this.Human = Human;

        this.AffDelay = new Dictionary<String, int>();

        this.BoolStats = new Dictionary<String, bool>();
        this.FloatStats = new Dictionary<String, float>();

        this.Tags = new CharacterTags();

        _InitalizeSymptomList();

        NTHumans.Add(Human, this);

        if (NTConfig.Get("NT_DEBUG_MODE", false)) HF.Print($"New NTHuman {this.Human.Name} created !");

        foreach (var item in NTStats.StatRegistry)
        {
            string name = item.Key;
            NTStats.NTStat stat = item.Value;

            if (stat is NTStats.NTStatBool)
            {
                this.BoolStats.Add(name, ((NTStats.NTStatBool)stat).DefaultValue);
            }
            else if (stat is NTStats.NTStatFloat)
            {
                this.FloatStats.Add(name, ((NTStats.NTStatFloat)stat).DefaultStrength);
            }
        }
    }


    /// <summary>
    /// Returns the NTHuman instance associated with the given Character. If no NTHuman exists for that Character, returns null.
    /// </summary>
    public static NTHuman? getNTHumanFromCharacter(Character Human)
    {
        if (NTHumans.TryGetValue(Human, out var alive)) return alive;
        if (DeadNTHumans.TryGetValue(Human, out var dead)) return dead;

        return null;
    }

    public static void MarkDead(NTHuman Human)
    {
        if (NTHumans.Remove(Human.Human))
        {
            DeadNTHumans[Human.Human] = Human;
            NTC.CharacterSpeedMultipliers.Remove(Human);
        }
    }

    public static void MarkAlive(NTHuman Human)
    {
        if (DeadNTHumans.Remove(Human.Human))
        {
            NTHumans[Human.Human] = Human;
        }
    }

    #region Update
    // ==== UPDATE ====

    /// <summary>
    /// Gets called at the beginning of the Human Update cycle. Calls "Neurotrauma.HumanUpdate.PreHook" event.
    /// </summary>
    /// <param name="deltaTime"></param>
    public void PreHook(float deltaTime)
    {
        EventService.Call("Neurotrauma.HumanUpdate.PreHook", this, deltaTime);
        return;
    }

    /// <summary>
    /// First calls "Neurotrauma.HumanUpdate.FetchAfflictions" event, then returns a list of every afflictions present on the character that have are defined by Neurotrauma or its addon combined with the Limb they are on. Non limb specific afflictions are associated with thei indicator limb. Constant afflictions are added at the end.
    /// </summary>
    /// <param name="priorities"></param>
    /// <returns></returns>
    public List<KeyValuePair<string, LimbType>> FetchAfflictions(List<AfflictionPriority> priorities)
    {
        EventService.Call("Neurotrauma.HumanUpdate.FetchAfflictions", this, priorities);
        IReadOnlyCollection<Affliction> afflictions = this.Human.CharacterHealth.GetAllAfflictions();

        var r = new List<KeyValuePair<string, LimbType>>();

        foreach (var aff in this.Human.CharacterHealth.GetAllAfflictions())
        {
            NTAfflictionPrefab? NTPrefab = Initialization.NTAfflLoader.Get(aff.Identifier.ToString());
            if (NTPrefab == null) continue;

            // Only fetch afflictions whose priority is part of this cycle
            if (!priorities.Contains(NTPrefab.Priority)) continue;

            if (aff.Prefab.LimbSpecific)
            {
                r.Add(new KeyValuePair<string, LimbType>(
                    aff.Prefab.Identifier.ToString(),
                    HF.NormalizeLimbType(this.Human.CharacterHealth.GetAfflictionLimb(aff).type)));
            }
            else
            {
                r.Add(new KeyValuePair<string, LimbType>(
                    aff.Prefab.Identifier.ToString(),
                    HF.NormalizeLimbType(aff.Prefab.IndicatorLimb)));
            }
        }

        foreach (var affID in NTAfflictions.ConstantAfflicitonPrefabs)
        {
            NTAfflictionPrefab? prefab = Initialization.NTAfflLoader.Get(affID);

            // technically useless check 
            if (prefab == null) continue;

            // Limb specific constant affID gets called on every limbs
            if (prefab.LimbSpecific)
            {
                foreach (var limb in HF.LimbsToCheck)
                {
                    var kvp = new KeyValuePair<string, LimbType>(affID, limb);

                    if (!r.Contains(kvp)) r.Add(kvp);
                }


            } else
            {
                if (!r.Any(x => x.Key == affID))
                {
                    AfflictionPrefab? i = AfflictionPrefab.Prefabs.Find(x => x.Identifier == affID);

                    if (i == null) continue;

                    var kvp = new KeyValuePair<string, LimbType>(affID, i.IndicatorLimb);

                    if (!r.Contains(kvp)) r.Add(kvp);

                }

            }

        } 

        return r;
        
    }

    /// <summary>
    /// First calls UpdateSymptoms() then calls every NTAffliction Update function for every NTAffliction in the given list.
    /// </summary>
    /// <param name="AfflictionsList">The list of affliction IDs with their target LimbType</param>
    public void UpdateAfflictions(List<KeyValuePair<string, LimbType>> AfflictionsList, float deltaTime)
    {
        TickSymptoms();

        EventService.Call("Neurotrauma.HumanUpdate.UpdateAfflictions", this, AfflictionsList, deltaTime);

        // Contains the delayed update times for limbs
        Dictionary<string,int> limbUpdateDelays = new Dictionary<string,int>();

        foreach (var kvp in AfflictionsList)
        {
            string affID = kvp.Key;
            LimbType limb = kvp.Value;

            var aff = Initialization.NTAfflLoader.Get(affID);

            if (aff == null)
            {
                HF.PrintError($"Error getting a NTAfflictionPrefab from the ID {affID} : The ID does not match any NTAfflictionPrefab!");
                continue;
            }

            if (aff.Delay != 0)
            {
                if (this.AffDelay.TryGetValue(affID, out var delay))
                {
                    if (delay != aff.Delay)
                    {
                        this.AffDelay[affID] = delay + 1;
                    }
                }
                else
                {
                    this.AffDelay.Add(affID, 1);
                    continue;
                }
            }

            // Should be updated ? Not present ? Set it as default value

            if (aff.DefaultStrength != 0)
            {
                if (aff.LimbSpecific)
                {
                    if (!this.HasAfflictionLimb(affID, limb))
                    {
                        this.SetAfflictionLimb(affID, limb, aff.DefaultStrength);
                    }
                }
                else
                {
                    if (!this.HasAffliction(affID))
                    {
                        this.SetAffliction(affID, aff.DefaultStrength);
                    }
                }
            }

            // Priority afflictions only run every N cycles, so they need N times the deltaTime.
            // Constant afflictions run every cycle, so they keep the plain deltaTime.
            // Why did cookie forgor?
            float affDeltaTime = deltaTime;

            if (!NTAfflictions.ConstantAfflicitonPrefabs.Contains(affID))
            {
                affDeltaTime = deltaTime
                    * NTHumanUpdate.GetUpdateInterval(aff.Priority)
                    / NTHumanUpdate.GetUpdateInterval(AfflictionPriority.HIGH);
            }

            if (aff.DelayLimbUpdates && aff.LimbSpecific)
            {
                if (!limbUpdateDelays.ContainsKey(affID))
                {
                    limbUpdateDelays[affID] = 0;
                }
                limbUpdateDelays[affID] += 2;
                HF.Wait(
                () => {
                    aff.Update(this, affID, limb, affDeltaTime);
                }, 2 + limbUpdateDelays[affID]);
            }
            else
            {
                aff.Update(this, affID, limb, affDeltaTime);
            }

        }
    }

    public void PostHook(float deltaTime)
    {
        EventService.Call("Neurotrauma.HumanUpdate.PostHook", this, deltaTime);

        SetAffliction("slowdown", Math.Clamp(100*(1f - GetFloatStat("speedmultiplier")), 0, 100));

        if (this.Human != null && this.Human.IdFreed == false)
        {
            this.Human.SetStun((float)GetAfflictionStrength("stun"));

            if (this.Human.Health < 0)
            {
                SetSymptomTrue("unconsciousness", 2);
                SetAffliction("unconsciousness", 100);
            }

            SetFloatStat("speedmultiplier", 1f);
            NTC.CharacterSpeedMultipliers.Remove(this);

        }

        return;
    }

    #endregion


}