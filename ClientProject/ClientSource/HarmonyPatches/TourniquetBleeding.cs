
namespace Neurotrauma
{
    [HarmonyPatch]
    public static class BleedingParticlesPatch
    {
        [HarmonyPatch(typeof(CharacterHealth), "UpdateBleedingProjSpecific"), HarmonyPrefix]
        public static bool Prefix_UpdateBleedingProjSpecific(CharacterHealth __instance, Limb targetLimb)
        {
            return targetLimb == null || __instance.GetAffliction("tourniqueted".ToIdentifier(), targetLimb)?.Strength is not > 0f;
        }
    }
}