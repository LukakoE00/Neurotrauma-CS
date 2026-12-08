using Barotrauma;
using MoonSharp.Interpreter;
using System.Security.Cryptography;

namespace Neurotrauma;

// Code was based off the "AfflictionHusk" implementation in Barotrauma.
public partial class Symptom : Affliction
{
    public readonly NTAfflictions.NTAfflictionPrefab? ntAffPrefab;
    public readonly AfflictionPrefab? SymPrefab;
    public Character character;
    public NTHuman ?ntHuman;
    public LimbType onLimb = LimbType.Torso;

    private float SymptomDuration 
    {
        get => SymptomDuration;
        set
        {
        // Erase the symptom when the duration is less then or equal to 0
        if (value <= 0)
            {
                this.Strength = 0;
                ntHuman?.RemoveSymptomFromLimb(this, ntAffPrefab, onLimb);
            }
        }
    }

    public Symptom(AfflictionPrefab prefab, float strength, float symptomDuration) : base(prefab, strength)
    {
        HF.Print($"Symptom test! {prefab.Name}");

        ntAffPrefab = Initialization.NTAfflLoader.Get(Identifier.ToString());
        SymPrefab = prefab;
        SymptomDuration = symptomDuration;

        if (SymPrefab == null)
        {
            HF.PrintError("Error in symptom definition: the prefab is of wrong type!");
        }

    }

    public void Register(Character newCharacter, LimbType limb, int duration = 2)
    {
        character = newCharacter;
        ntHuman = NTHuman.getNTHumanFromCharacter(newCharacter);
        SymptomDuration = 2;
        onLimb = limb;

        if (newCharacter == null)
        {
            Strength = 0;
            return;
        }

        ntHuman?.RegisterSymptomToLimb(this, ntAffPrefab, limb);
    }

    // We need to override this so we can get the character!
    public override void Update(CharacterHealth characterHealth, Limb targetLimb, float deltaTime)
    {
        HF.Print("Update Symptom!");
        base.Update(characterHealth, targetLimb, deltaTime);
    }

    public void Tick()
    {
        RemoveDuration(1);
    }

    public void AddDuration(int Val)
    {
        SymptomDuration += Val;
    }

    public void RemoveDuration(int Val)
    {
        SymptomDuration -= Val;
    }


    public void SetDuration(int Val)
    {
        SymptomDuration = Val;
    }

}
