namespace Neurotrauma;

public static class CharacterEvents
{

    private static void GibbNearbyPeople(Dictionary<NTHuman, Double> People, NTHuman? Person)
    {
        if (Person == null) return;

        foreach (KeyValuePair<NTHuman, Double> kvp in People)
        {
            Double GibbAmount = kvp.Value;
            Character GibbingPerson = kvp.Key.Human;
            if (kvp.Key.Human.CurrentHull == Person.Human.CurrentHull)
            {
                Vector2 GibbingDirection = Person.Human.WorldPosition - GibbingPerson.WorldPosition;
                string xDirection = GibbingDirection.X < 0 ? "left" : "right";
                string yDirection = GibbingDirection.Y < 0 ? "top" : "bottom";
                List<string> Directions = new List<string>() { xDirection, yDirection };

                foreach (string direction in Directions)
                {
                    HF.AddAffliction(GibbingPerson, $"gibbed_splatter_{direction}1", (float)(100 - GibbAmount));
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                    {
                        HF.AddAffliction(GibbingPerson, $"gibbed_splatter_{direction}2", (float)(100 - GibbAmount));
                    }, 50);
                    LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                    {
                        HF.AddAffliction(GibbingPerson, $"gibbed_{direction}", (float)(100 - GibbAmount) / 2);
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
            //DynamicOptimizer.OptimizeHuman(h);

            if (h.Human.teamID == CharacterTeamType.Team1)
            {
                h.AddAffliction("luabotomy", 0.1f);
            }

        }, 1000);
    }

    public static void OnCharacterDeath(params object[] args)
    {
        if (args.Length < 1 || args[0] is not Character character) { return; }
        if (character == null || character.IdFreed) { return; }
        if (!character.IsHuman) { return; }

        if (NTConfig.Get("NT_fancyGibbing", true))
        {
            List<string> gibbReasons = new() { "blunttrauma", "gunshotwound", "deeptissueinjury", "lacerations" };
            string afflictionDeath = character.CauseOfDeath.Affliction?.Identifier.ToString() ?? "";
            double maxDistance = 300;

            if (gibbReasons.Contains(afflictionDeath))
            {
                // For our gibbing effect!
                var People = HF.GetNTHumansTo(character, maxDistance);
                GibbNearbyPeople(People, NTHuman.getNTHumanFromCharacter(character));
            }
        }

        NTHuman? human = NTHuman.getNTHumanFromCharacter(character);
        if (human == null) { return; }

        NTHuman.MarkDead(human);
    }
}