using MoonSharp.Interpreter;

namespace Neurotrauma;


public class Symptom : Affliction
{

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
        PendingGrainEffectStrength = Prefab.GrainBurst;
        _strength = strength;
        Identifier = prefab.Identifier;
        Duration = prefab.Duration;
        foreach (AfflictionPrefab.PeriodicEffect periodicEffect in prefab.PeriodicEffects)
        {
            PeriodicEffectTimers[periodicEffect] = Rand.Range(periodicEffect.MinInterval, periodicEffect.MaxInterval);
        }

        SymptomDuration = symptomDuration;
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
