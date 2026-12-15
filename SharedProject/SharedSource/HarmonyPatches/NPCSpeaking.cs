
using Barotrauma.Networking;

namespace Neurotrauma
{
    public static class SpeakAboutIssuesPatch
    {
        // A list that contains the Identifier of an affliction, the strength at which a character should report them, and the amount of unique voicelines.
        private static readonly List<(string Identifier, float MinStrength, int VoiceLineCount)> Afflictions = new()
        {
            // AffIdentifier    MinStrength  #OfLines
            ("fracturedneck",        1f,        2),
            ("carotidarterialcut",   1f,        2),
            ("arterialcut",          1f,        2),
            ("vomitingblood",        1f,        3),
            ("paleskin",             1f,        2),
            ("confusion",            1f,        3),
            ("lightheadedness",      1f,        3),
            ("abdominalpain",        1f,        3),
            ("inflammation",         1f,        3),
            ("gangrene",             1f,        3),
            ("fever",                1f,        3),
            ("headache",             1f,        4),
            ("blurredvision",        1f,        3),
            ("fracturedribs",        10f,       3),
            ("fracturedskull",       10f,       3),
            ("fracturedextremity",   10f,       3),
            ("dislocation",          10f,       3),
            ("chestpain",            1f,        2),
            ("weakness",             1f,        2),
            ("sweating",             1f,        3),
            ("shortnessofbreath",    1f,        3),
            ("bloating",             1f,        2),
            ("legswelling",          1f,        2),
            ("craving",              1f,        2),
            ("palpitations",         1f,        3)
        };

        /// <summary>
        /// Registers an affliction (or updates its threshold/voiceline count if already present) for the NPC 'SpeakAboutIssues' Patch.
        /// </summary>
        /// <param name="Identifier"></param>
        /// <param name="MinStrength"></param>
        /// <param name="VoiceLineCount">How many numbered voicelines exist in the Localization File. Defaults to 1.</param>
        public static void AddAfflictionToSpeakAbout(string Identifier, float MinStrength, int VoiceLineCount = 1)
        {
            int existingIndex = Afflictions.FindIndex(a => a.Identifier == Identifier);

            // If it already exists, update the entry; else we add a new entry to the list.
            if (existingIndex >= 0)
            {
                Afflictions[existingIndex] = (Identifier, MinStrength, VoiceLineCount);
            }
            else
            {
                Afflictions.Add((Identifier, MinStrength, VoiceLineCount));
            }
        }

        // How long before the same affliction's voiceline can be said again by the same character.
        private const double IntervalBetweenSameMessage = 600.0;

        // How long a character waits after any voiceline before saying another one (to prevent spamming chat).
        private const double IntervalBetweenAnyMessage = 30.0;

        // Per-character record of when voicelines were last said.
        private sealed class SpeechState
        {
            public double LastAnyMessageTime = double.NegativeInfinity;
            public readonly Dictionary<string, double> LastMessageTimes = new();
        }

        // Weak table allow entries to be garbage collected
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Character, SpeechState> SpeechStates = new();

        public static void Postfix_SpeakAboutIssues(HumanAIController __instance)
        {
            // Speaking is handled serverside
            if (GameMain.NetworkMember?.IsClient == true) return;

            Character character = __instance.Character;
            SpeechState state = SpeechStates.GetOrCreateValue(character);
            double now = Timing.TotalTime;

            // Only one voiceline per character every IntervalBetweenAnyMessage seconds, so many afflictions don't cause a burst of lines.
            if (now - state.LastAnyMessageTime < IntervalBetweenAnyMessage) return;

            ChatMessageType chatType = ChatMessage.CanUseRadio(character) ? ChatMessageType.Radio : ChatMessageType.Default;

            // Go over the List above (in priority order) and say the first affliction the character has that isn't on cooldown.
            foreach (var (Identifier, MinStrength, VoiceLineCount) in Afflictions)
            {
                // Afflictions still on cooldown are skipped, so they don't block the ones below them.
                if (state.LastMessageTimes.TryGetValue(Identifier, out double lastTime) && now - lastTime < IntervalBetweenSameMessage) continue;
                if (!HF.HasAffliction(character, Identifier, MinStrength)) continue;

                // Randomly pick a VoiceLine from Localization, based on the 'known' amount of them.
                int VoiceLineToSay = Rand.Range(1, VoiceLineCount + 1);
                string LocalizationKey = $"npcdialogsym.{Identifier}_{VoiceLineToSay}";
                string Message = TextManager.Get(LocalizationKey).Value;

                // If the rolled VoiceLine doesnt exist in this language, default to the first one (which SHOULD!! exist).
                if (string.IsNullOrEmpty(Message) && VoiceLineToSay != 1)
                {
                    LocalizationKey = $"npcdialogsym.{Identifier}_1";
                    Message = TextManager.Get(LocalizationKey).Value;
                }

                // If the message is STILL empty then something went wrong!! Throw an error for that affliction.
                if (string.IsNullOrEmpty(Message))
                {
                    HF.PrintError($"NPC Voiceline for Affliction {Identifier} was not found! Possibly empty localization?");
                    continue;
                }

                // Play the selected message on the Radio.
                int DelayBeforeSendingMessage = Rand.Range(0, 5);

                character.Speak(Message, chatType, DelayBeforeSendingMessage, new Identifier($"{Identifier}DialogSym"), (float)IntervalBetweenSameMessage);

                state.LastMessageTimes[Identifier] = now;
                state.LastAnyMessageTime = now;
                break;
            }
        }
    }
}