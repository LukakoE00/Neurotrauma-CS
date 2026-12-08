using Barotrauma;
using Barotrauma.Items.Components;
using Neurotrauma;
using System.Security.Cryptography;

[HarmonyPatch]
public static class HarmonyPatches
{
    // ApplyDamage
    [HarmonyPatch(typeof(CharacterHealth), "ApplyDamage", new Type[] { typeof(Limb), typeof(AttackResult), typeof(bool), typeof(bool) }), HarmonyPrefix] 
    private static void ApplyDamage_Prefix(CharacterHealth __instance, Limb hitLimb, AttackResult attackResult, bool allowStacking, bool recalculateVitality) 
    { 
        OnDamaged.Override_ApplyDamage(__instance, hitLimb, attackResult, allowStacking, recalculateVitality); 
    }

    // DamageLimb
    [HarmonyPatch(typeof(Character), "DamageLimb", new Type[] { typeof(Vector2), typeof(Limb), typeof(IEnumerable<Affliction>), typeof(float), typeof(bool), typeof(Vector2), typeof(Character), typeof(float), typeof(bool), typeof(float), typeof(bool), typeof(bool), typeof(bool) }), HarmonyPrefix]
    private static void DamageLimb_Prefix(Character __instance, Vector2 worldPosition, Limb hitLimb, IEnumerable<Affliction> afflictions, float stun, bool playSound, Vector2 attackImpulse, Character attacker, float damageMultiplier, bool allowStacking, float penetration, bool shouldImplode, bool ignoreDamageOverlay, bool recalculateVitality)
    {
        OnDamaged.Override_DamageLimb(__instance, worldPosition, hitLimb, afflictions, stun, playSound, attackImpulse, attacker, damageMultiplier, allowStacking, penetration, shouldImplode, ignoreDamageOverlay, recalculateVitality);
    }

    // Item Use
    [HarmonyPatch(typeof(Item), "Use", new Type[] { typeof(float), typeof(Character), typeof(Limb), typeof(Entity), typeof(Character) }), HarmonyPrefix]
    private static void Use_Prefix(Item __instance, float deltaTime, Character user, Limb targetLimb, Entity useTarget, Character userForOnUsedEvent)
    {
        NTItems.Override_Use(__instance, deltaTime, user, targetLimb, useTarget, userForOnUsedEvent);
    }

    // Apply Treatment
    [HarmonyPatch(typeof(Item), "ApplyTreatment", new Type[] { typeof(Character), typeof(Character), typeof(Limb) }), HarmonyPrefix]
    private static void ApplyTreatment_Prefix(Item __instance, Character user, Character character, Limb targetLimb)
    {
        NTItems.Override_ApplyTreatment(__instance, user, character, targetLimb);
    }

    // Bleeding Affliction
    [HarmonyPatch(typeof(AfflictionBleeding), "Update", new Type[] { typeof(CharacterHealth), typeof(Limb), typeof(float) }), HarmonyPrefix]
    private static bool BleedingUpdate_Prefix(AfflictionBleeding __instance, CharacterHealth characterHealth, Limb targetLimb, float deltaTime)
    {
        bool ntAddsThisBloodLoss = __instance.Identifier == "bleeding"
            && NTHuman.getNTHumanFromCharacter(characterHealth.Character)?.HasAffliction("luabotomy") == true;
        return !ntAddsThisBloodLoss || CharacterPatches.Override_BleedingUpdate(characterHealth, targetLimb, deltaTime);
    }

    // NPC Speak About Issues
    [HarmonyPatch(typeof(HumanAIController), "SpeakAboutIssues"), HarmonyPostfix]
    private static void SpeakAboutIssues_Postfix(HumanAIController __instance)
    {
        SpeakAboutIssuesPatch.Postfix_SpeakAboutIssues(__instance);
    }

    // Character Revive
    [HarmonyPatch(typeof(Character), nameof(Character.Revive)), HarmonyPrefix]
    private static void Revive_Prefix(Character __instance, ref bool removeAfflictions)
    {
        RevivePatch.Prefix_Revive(__instance, ref removeAfflictions);
    }

    [HarmonyPatch(typeof(Character), nameof(Character.Revive)), HarmonyPostfix]
    private static void Revive_Postfix(Character __instance)
    {
        RevivePatch.Postfix_Revive(__instance);
    }

    // Surgery Table Controller Update
    [HarmonyPatch(typeof(Controller), "Update"), HarmonyPrefix] 
    private static void SurgeryTableController_Update_Prefix(Controller __instance) 
    { 
        NTSurgeryTable.SurgeryTableControllerOverride.Prefix_Update(__instance); 
    }

    [HarmonyPatch(typeof(Controller), "Update"), HarmonyPostfix] 
    private static void SurgeryTableController_Update_Postfix() 
    { 
        NTSurgeryTable.SurgeryTableControllerOverride.Postfix_Update(); 
    }

    // Surgery Table Character Selection
    [HarmonyPatch(typeof(Character), "SelectedCharacter", MethodType.Setter), HarmonyPrefix] 
    private static bool SurgeryTable_SetSelectedCharacter_Prefix(Character __instance, Character value) 
    { 
        return NTSurgeryTable.SurgeryTableControllerOverride.Prefix_SetSelectedCharacter(__instance, value); 
    }

    // Adjust Aim wobble
    [HarmonyPatch(typeof(AnimController), "GetAimWobble", new Type[] { typeof(Limb), typeof(Limb), typeof(Item) }), HarmonyPrefix]
    private static bool GetAimWobble_Prefix(AnimController __instance, ref float __result)
    {
        return AimWobblePatch.Prefix_GetAimWobble(__instance, ref __result);
    }

    // Disable vanilla bot rescue targeting
    [HarmonyPatch(typeof(AIObjectiveRescueAll), "IsValidTarget", new Type[] { typeof(Character) }), HarmonyPrefix]
    private static bool AIObjectiveRescueAll_IsValidTarget_Prefix(ref bool __result)
    {
        return AIObjectiveRescueAllPatch.Prefix_IsValidTarget(ref __result);
    }

    // Fire Patch
    [HarmonyPatch(typeof(Character), "ApplyStatusEffects", new Type[] { typeof(ActionType), typeof(float), typeof(Limb), typeof(ISerializableEntity) }), HarmonyPostfix]
    private static void ApplyStatusEffects_Postfix(Character __instance, ActionType actionType, float deltaTime)
    {
        BurningPatch.Postfix_ApplyStatusEffects(__instance, actionType, deltaTime);
    }


    // Knees on the ground hands in the air patch (symptom)
    [HarmonyPatch(typeof(CharacterHealth), "ApplyAffliction", new Type[] { typeof(Limb), typeof(Affliction) , typeof(bool), typeof(bool) , typeof(bool) }), HarmonyPrefix]
    private static bool ConvertAfflictionToSymptom_PreFix(CharacterHealth __instance, Limb targetLimb, Affliction affliction, bool allowStacking = true, bool ignoreUnkillability = false, bool recalculateVitality = true)
    {

        return true;

        NTAfflictions.NTAfflictionPrefab? NTPrefab = Initialization.NTAfflLoader.Get(affliction.Identifier.ToString());

        if ((!(affliction is Symptom)) && NTPrefab != null && NTPrefab.Symptom)
        {
            HF.Print($"Aff Type of {affliction}: {affliction.Prefab.AfflictionType}");

            NTHuman? ntHuman = NTHuman.getNTHumanFromCharacter(__instance.Character);

            if (ntHuman == null)
            {
                return true;
            }

            Symptom ReplacementSym = new(affliction.Prefab, affliction.Strength, 2);
            ntHuman.RegisterSymptomToLimb(ReplacementSym, NTPrefab, targetLimb.type);
            __instance.ApplyAffliction(targetLimb, ReplacementSym, allowStacking, ignoreUnkillability, recalculateVitality);

            return false; // Prevent execution
        }
        return true;
    }

}