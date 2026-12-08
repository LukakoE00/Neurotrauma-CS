using Barotrauma;
using Barotrauma.LuaCs.Compatibility;
using MonoMod.RuntimeDetour;
using static Neurotrauma.NTAfflictions;
using static Neurotrauma.NTAfflictions.NTSymptoms;

namespace Neurotrauma;

public partial class NTHuman
{
    // ========== STATS    ==========

    public Affliction GetAffliction(string AfflictionID)
    {
        return HF.GetAffliction(this.Human, AfflictionID);
    }

    public Affliction? GetAfflictionLimb(string AfflictionID, LimbType Limb)
    {
        return HF.GetAfflictionLimb(this.Human, AfflictionID, Limb);
    }

    public float GetAfflictionStrength(string AfflictionID, float DefaultValue = 0f)
    {
        return HF.GetAfflictionStrength(this.Human, AfflictionID, DefaultValue);
    }

    public float GetAfflictionStrengthLimb(string AfflictionID, LimbType Limb, float DefaultValue = 0f)
    {
        return HF.GetAfflictionStrengthLimb(this.Human, Limb, AfflictionID, DefaultValue);
    }

    public void AddAffliction(string AfflictionID, float Strength, NTHuman Aggressor) => AddAffliction(AfflictionID, Strength, Aggressor.Human);

    public void AddAffliction(string AfflictionID, float Strength, Character? Aggressor = null)
    {
        HF.AddAffliction(this.Human, AfflictionID, Strength, Aggressor);
    }

    public void AddAfflictionLimb(string AfflictionID, LimbType Limb, float Strength, NTHuman Aggressor) => AddAfflictionLimb(AfflictionID, Limb, Strength, Aggressor.Human);

    public void AddAfflictionLimb(string AfflictionID, LimbType Limb, float Strength, Character? Aggressor = null)
    {
        HF.AddAfflictionLimb(this.Human, AfflictionID, Limb, Strength, Aggressor);
    }

    public void AddAfflictionResisted(string AfflictionID, float Strength, Character? Aggressor = null)
    {
        HF.AddAfflictionResisted(this.Human, AfflictionID, Strength, Aggressor);
    }

    public void SetAffliction(string AfflictionID, float Strength, Character? Aggressor = null)
    {
        HF.SetAffliction(this.Human, AfflictionID, Strength, Aggressor);
    }

    public void SetAfflictionLimb(string AfflictionID, LimbType Limb, float Strength, Character? Aggressor = null)
    {
        HF.SetAfflictionLimb(this.Human, AfflictionID, Limb, Strength, Aggressor);
    }

    public bool HasAffliction(string AfflictionID = "", float MinAmount = 0)
    {
        return HF.HasAffliction(this.Human, AfflictionID, MinAmount);
    }

    public bool HasAfflictionLimb(string AfflictionID = "", LimbType TargetLimb = LimbType.Torso, float MinAmount = 0)
    {
        return HF.HasAfflictionLimb(this.Human, AfflictionID, TargetLimb, MinAmount);
    }

    public bool HasAfflictionExtremity(string AfflictionID = "", LimbType GivenLimbType = LimbType.Torso, double MinAmount = 0.5)
    {
        return HF.HasAfflictionExtremity(this.Human, AfflictionID, GivenLimbType, MinAmount);
    }

    // ========== SYMPTOMS ==========

    /// <summary>
    /// Make a symptom visible for the given Duration on the given Character. The duration is in amount of HumanUpdate cycles (should be 2s by default); the recommended Duration is 2. The LimbType is only relevant if the affliction is limbspecific.
    /// </summary>
    public void SetSymptomTrue(string AfflictionID, int Duration, LimbType Limb = LimbType.None)
    {
        NTAfflictionPrefab? aff = Initialization.NTAfflLoader.Get(AfflictionID);

        if (aff == null)
        {
            HF.PrintError($"Error getting a NTAfflictionPrefab from the ID {AfflictionID} : The ID does not match any NTAfflictionPrefab!");
            return;
        }

        SetSymptomTrue(aff, Duration, Limb);
    }

    /// <summary>
    /// Make a symptom visible for the given Duration on the given Character. The duration is in amount of HumanUpdate cycles (should be 2s by default); the recommended Duration is 2. The LimbType is only relevant if the affliction is limbspecific.
    /// </summary>
    public void SetSymptomTrue(NTAfflictionPrefab Affliction, int Duration, LimbType Limb = LimbType.None)
    {
        if (!Affliction.Symptom)
        {
            HF.PrintError($"Trying to interact with the Affliction {Affliction.ID} but it isn't a symptom!");
            return;
        }

        // Characters with AlwaysStayConscious never go unconscious
        if (Affliction.ID == "unconsciousness" && this.Human.HasAbilityFlag(AbilityFlags.AlwaysStayConscious))
        {
            return;
        }

        _RegisterSymptom(Affliction, Duration, Limb);
    }

    /// <summary>
    /// Instantly removes a symptom. The LimbType is only relevant if the affliction is limbspecific.
    /// </summary>
    public void SetSymptomFalse(string AfflictionID, LimbType Limb = LimbType.None)
    {
        NTAfflictionPrefab? aff = Initialization.NTAfflLoader.Get(AfflictionID);

        if (aff == null)
        {
            HF.PrintError("Error getting a NTAfflictionPrefab from the ID : The ID does not match any NTAfflictionPrefab!");
            return;
        }

        SetSymptomFalse(aff, Limb);
    }

    /// <summary>
    /// Instantly removes a symptom. The LimbType is only relevant if the affliction is limbspecific.
    /// </summary>
    public void SetSymptomFalse(NTAfflictionPrefab Affliction, LimbType Limb = LimbType.None)
    {
        if (!Affliction.Symptom)
        {
            HF.PrintError($"Trying to interact with the Affliction {Affliction.ID} but it isn't a symptom!");
            return;
        }

        if (!LimbSymptomStorage.ContainsKey(Limb)) return;
        if (LimbSymptomStorage[Limb].ContainsKey(Affliction.ID)) { return; }
        LimbSymptomStorage[Limb].Remove(Affliction.ID);
        SymptomList.Remove(Affliction);
    }

    /// <summary>
    /// Checks if a symptom is present. The LimbType is only relevant if the affliction is limbspecific.
    /// </summary>
    public bool HasSymptom(string AfflictionID, LimbType Limb = LimbType.None)
    {
        NTAfflictionPrefab? aff = Initialization.NTAfflLoader.Get(AfflictionID);

        if (aff == null)
        {
            HF.PrintError($"Error getting a NTAfflictionPrefab from the ID {AfflictionID} : The ID does not match any NTAfflictionPrefab!");
            return false;
        }

        return this.HasSymptom(aff, Limb);
    }

    /// <summary>
    /// Checks if a symptom is present. The LimbType is only relevant if the affliction is limbspecific.
    /// </summary>
    public bool HasSymptom(NTAfflictionPrefab Affliction, LimbType Limb = LimbType.None)
    {
        if (!Affliction.Symptom)
        {
            HF.PrintError($"Trying to interact with the Affliction {Affliction.ID} but it isn't a symptom!");
            return false;
        }

        if (Affliction.LimbSpecific == false) Limb = LimbType.None;

        if (!LimbSymptomStorage.ContainsKey(Limb)) return false;

        return LimbSymptomStorage[Limb].ContainsKey(Affliction.ID);

    }

    private Dictionary<NTAfflictionPrefab, Symptom> SymptomList = new Dictionary<NTAfflictionPrefab, Symptom>();
    private Dictionary<LimbType, Dictionary<string, NTAfflictionPrefab>> LimbSymptomStorage = new() { };
    private Dictionary<string, NTAfflictionPrefab> HeadSymptomStorage = new() { };
    private Dictionary<string, NTAfflictionPrefab> TorsoSymptomStorage = new() { };
    private Dictionary<string, NTAfflictionPrefab> LeftArmSymptomStorage = new() { };
    private Dictionary<string, NTAfflictionPrefab> RightArmSymptomStorage = new() { };
    private Dictionary<string, NTAfflictionPrefab> LeftLegSymptomStorage = new() { };
    private Dictionary<string, NTAfflictionPrefab> RightLegSymptomStorage = new() { };


    /// <summary>
    /// This counts down the duration of every symptoms and remove the ones where duration reaches 0.
    /// </summary>
    public void TickSymptoms()
    {
        foreach (KeyValuePair<NTAfflictionPrefab, Symptom> kvp in SymptomList)
        {
            kvp.Value?.Tick();
        }
    }

    // I hate this
    private void _InitalizeSymptomList()
    {
        LimbSymptomStorage = new() {{ LimbType.Head,    HeadSymptomStorage },    { LimbType.Torso, TorsoSymptomStorage },
                                    { LimbType.LeftArm, LeftArmSymptomStorage }, { LimbType.RightArm, RightArmSymptomStorage },
                                    { LimbType.LeftLeg, LeftLegSymptomStorage }, { LimbType.RightLeg, RightLegSymptomStorage } };
    }

    /// <summary>
    /// Adds a Symptom Affliction to the character
    /// </summary>
    /// <param name="Aff"></param>
    /// <param name="Duration"></param>
    /// <param name="limb"></param>
    private Symptom? _RegisterSymptom(NTAfflictionPrefab Aff, int Duration, LimbType limb)
    {

        AfflictionPrefab.Prefabs.TryGet(Aff.ID, out AfflictionPrefab? Prefab);

        if (Prefab == null)
        {
            return null;
        }

        Symptom NewSymptom = new(Prefab, 100f, Duration);
        NewSymptom.ntHuman = this;
        NewSymptom.character = this.Human;
        Limb CharacterLimb = HF.GetCharacterLimb(Human, limb);

        if (CharacterLimb == null)
        {
            return null;
        }

        if (!LimbSymptomStorage.ContainsKey(limb)) return null;

        if (LimbSymptomStorage[limb].TryGetValue(Aff.ID, out var result))
        {

        }

        Human.CharacterHealth.ApplyAffliction(CharacterLimb, NewSymptom);
        RegisterSymptomToLimb(NewSymptom, Aff, limb);

        return NewSymptom;
    }


    public void RegisterSymptomToLimb(Symptom NewSymptom, NTAfflictionPrefab Aff, LimbType limb)
    {
        if (!LimbSymptomStorage.ContainsKey(limb)) return;

        SymptomList[Aff] = NewSymptom;
        LimbSymptomStorage[limb][Aff.ID] = Aff;
    }

    public void RemoveSymptomFromLimb(Symptom NewSymptom, NTAfflictionPrefab Aff, LimbType limb)
    {
        if (!LimbSymptomStorage.ContainsKey(limb)) return;

        SymptomList.Remove(Aff);
        LimbSymptomStorage[limb].Remove(Aff.ID);
    }

}