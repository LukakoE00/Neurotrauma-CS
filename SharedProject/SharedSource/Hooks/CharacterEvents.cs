using Barotrauma;

namespace Neurotrauma;

public static class CharacterEvents
{

    // Todo: Refactor this shit and make it good
    private static void GibbNearbyPeople(Dictionary<NTHuman,Double> People, NTHuman ?Person)
    {
        if (Person == null) return;

        foreach (KeyValuePair<NTHuman,Double> kvp in People)
        {
            Double GibbAmount = kvp.Value;
            Character GibbingPerson = kvp.Key.Human;
            if (kvp.Key.Human.CurrentHull == Person.Human.CurrentHull)
            {
                Vector2 GibbingDirection = Person.Human.WorldPosition - GibbingPerson.WorldPosition;
                if (GibbingDirection.X < 0)
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_splatter_left1", (float)(100 - GibbAmount));
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_splatter_left2", (float)(100 - GibbAmount));
                    }, 50);
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_left", (float)(100 - GibbAmount) /2);
                    }, 100);
                }
                else
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_splatter_right1", (float)(100 - GibbAmount));
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_splatter_right2", (float)(100 - GibbAmount));
                    }, 50);
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_right", (float)(100 - GibbAmount) / 2);
                    }, 100);
                }

                if (GibbingDirection.Y > 0)
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_splatter_top1", (float)(100 - GibbAmount));
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_splatter_top2", (float)(100 - GibbAmount));
                    }, 50);
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_top", (float)(100 - GibbAmount) / 2);
                    }, 100);
                }
                else
                {
                    HF.AddAffliction(GibbingPerson, "gibbed_splatter_bottom1", (float)(100 - GibbAmount));
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_splatter_bottom2", (float)(100 - GibbAmount));
                    }, 50);
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                        HF.AddAffliction(GibbingPerson, "gibbed_bottom", (float)(100 - GibbAmount) / 2);
                    }, 100);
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

        List<string> gibbReasons = new() { "blunttrauma", "gunshotwound", "deeptissueinjury", "lacerations" };
        string afflictionDeath = character.CauseOfDeath.Affliction.Identifier.ToString();
        double maxDistance = 300;

        if (NTConfig.Get("NT_fancyGibbing", true))
        {
            if (gibbReasons.Contains(afflictionDeath)) {
                // For our gibbing effect!
                var People = HF.GetNTHumansTo(character, maxDistance);
                GibbNearbyPeople(People, NTHuman.getNTHumanFromCharacter(character));
            }
        }

        NTHuman? human = NTHuman.getNTHumanFromCharacter(character);
        if (human == null) { return; }

        NTHuman.RemoveNTHuman(human);
    }
}