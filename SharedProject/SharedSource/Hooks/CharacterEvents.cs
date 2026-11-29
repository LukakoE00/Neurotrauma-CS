using Barotrauma;

namespace Neurotrauma;

public static class CharacterEvents
{

    private static void GibbNearbyPeople(Dictionary<NTHuman,Double> People, NTHuman ?Person)
    {
        if (Person == null) return;

        foreach (KeyValuePair<NTHuman,Double> kvp in People)
        {
            Double GibbAmount = kvp.Value/2;
            Character GibbingPerson = kvp.Key.Human;
            if (kvp.Key.Human.CurrentHull == Person.Human.CurrentHull)
            {
                Vector2 GibbingDirection = Person.Human.WorldPosition - GibbingPerson.WorldPosition;
                if (GibbingDirection.X < 0)
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_left", (float) GibbAmount);
                }
                else
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_right", (float)GibbAmount);
                }

                if (GibbingDirection.Y > 0)
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_top", (float)GibbAmount);
                }
                else
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_bottom", (float)GibbAmount);
                }
            }
        }
    }

    public static void OnCharacterCreated(params object[] args)
    {
        if (args.Length < 1 || args[0] is not Character character) { return; }
        if (!character.IsHuman) { return; }

        LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
        {
            var h = NTHuman.getNTHumanFromCharacter(character) ?? new NTHuman(character);

            if (h.Human.teamID == CharacterTeamType.Team1)
            {
                h.AddAffliction("luabotomy", 0.1f);
            }

        }, 1000);
    }

    public static void OnCharacterDeath(params object[] args)
    {
        if (args.Length < 1 || args[0] is not Character character) { return; }
        if (!character.IsHuman) { return; }

        // For our gibbing effect!
        var People = HF.GetNTHumansTo(character, 100);
        GibbNearbyPeople(People,NTHuman.getNTHumanFromCharacter(character));

        NTHuman? human = NTHuman.getNTHumanFromCharacter(character);
        if (human == null) { return; }

        NTHuman.RemoveNTHuman(human);
    }
}