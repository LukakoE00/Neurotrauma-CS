using Barotrauma;
using MoonSharp.Interpreter;

namespace Neurotrauma;

// Code was based off the "AfflictionHusk" implementation in Barotrauma.
public partial class Symptom : Affliction
{

    public readonly AfflictionPrefab? SymPrefab;
    private Character character;
    private NTHuman ?ntHuman;

    private float SymptomDuration 
    {
        get => SymptomDuration;
        set
        {
        // Erase the symptom when the duration is less then or equal to 0
        if (value <= 0)
            {
                this.Strength = 0;
            }
        }
    }

    public Symptom(AfflictionPrefab prefab, float strength, float symptomDuration) : base(prefab, strength)
    {
        HF.Print($"Symptom test! {prefab.Name}");

        SymPrefab = prefab;
        SymptomDuration = symptomDuration;

        if (SymPrefab == null)
        {
            HF.PrintError("Error in symptom definition: the prefab is of wrong type!");
        }

    }

    // We need to override this so we can get the character!
    public override void Update(CharacterHealth characterHealth, Limb targetLimb, float deltaTime)
    {
        HF.Print("Update Symptom!");

        if (SymPrefab == null) { return; }
        base.Update(characterHealth, targetLimb, deltaTime);
        if (ntHuman != null)
        {
            return;
        }
        character = characterHealth.Character;
        if (character == null) { return; }
        // Symptoms should only work on Humans!
        if (!character.IsHuman)
        {
            Strength = 0;
            return;
        }
        ntHuman = NTHuman.getNTHumanFromCharacter(character);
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
