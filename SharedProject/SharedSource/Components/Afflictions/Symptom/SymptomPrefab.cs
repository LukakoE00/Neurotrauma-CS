using MoonSharp.Interpreter;

namespace Neurotrauma;


public class SymptomPrefab : AfflictionPrefab
{
    public SymptomPrefab(ContentXElement element, AfflictionsFile file, Type type = null)
        : base(element, file, type)
    {
        HF.PrintUtility("Parsed Symptom Type");
    }

}
