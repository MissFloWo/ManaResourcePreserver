using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace MissFloWo.ManaResourcePreserver
{
    /// <summary>Installs the compatibility patch when RimWorld loads this assembly.</summary>
    [StaticConstructorOnStartup]
    internal static class Bootstrap
    {
        static Bootstrap()
        {
            var harmony = new Harmony("MissFloWo.ManaResourcePreserver");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            Log.Message("[Mana Resource Preserver] Harmony patches installed.");
        }
    }

    /// <summary>Blocks only Mana Odyssey spell damage to selected ISEKAI resources.</summary>
    [HarmonyPatch]
    internal static class Patch_Thing_TakeDamage
    {
        private static readonly HashSet<string> ProtectedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Isekai_SmallManaCore",
            "Isekai_ManaCore",
            "Isekai_BigManaCore",
            "Isekai_HugeManaCore",
            "Isekai_ReinforcementCore",
            "Isekai_ManaEssence",
            "Isekai_StarFragment",
            "Isekai_RespecOrb",
            "Isekai_HerosAwakeningScroll",
            "Isekai_ReincarnationCrystal",
            "Isekai_VillainsMask",
            "Isekai_SummoningCircleScroll",
            "Isekai_RegressionOrb"
        };

        private static bool apiLookupAttempted;
        private static MethodInfo spellHarmIs;
        private static bool apiWarningLogged;

        private static MethodBase TargetMethod()
        {
            var method = AccessTools.Method(typeof(Thing), "TakeDamage", new[] { typeof(DamageInfo) });
            if (method == null)
                Log.Error("[Mana Resource Preserver] Could not find Verse.Thing.TakeDamage(DamageInfo); protection patch was not installed.");
            return method;
        }

        private static bool Prefix(Thing __instance, DamageInfo dinfo)
        {
            if (__instance == null || __instance.def == null || !IsProtected(__instance.def.defName))
                return true;

            var isManaOdysseySpell = TryIsManaOdysseySpell(__instance, dinfo);
            if (isManaOdysseySpell == true)
                return false;

            // Missing or failing optional API must never make resources immune to ordinary damage.
            return true;
        }

        private static bool IsProtected(string defName)
        {
            return ProtectedNames.Contains(defName)
                || defName.StartsWith("Isekai_Rune_", StringComparison.OrdinalIgnoreCase);
        }

        /// <returns>True/false when the API succeeds; null when unavailable or it throws.</returns>
        private static bool? TryIsManaOdysseySpell(Thing victim, DamageInfo dinfo)
        {
            if (!apiLookupAttempted)
            {
                apiLookupAttempted = true;
                var apiType = AccessTools.TypeByName("ManaOdyssey.SpellHarm");
                if (apiType != null)
                {
                    spellHarmIs = AccessTools.Method(apiType, "Is", new[] { typeof(Thing), typeof(DamageInfo) });
                    if (spellHarmIs != null && (!spellHarmIs.IsPublic || !spellHarmIs.IsStatic || spellHarmIs.ReturnType != typeof(bool)))
                        spellHarmIs = null;
                }

                if (spellHarmIs == null)
                    LogApiWarning("Mana Odyssey SpellHarm.Is(Thing, DamageInfo) was not found. Damage will be allowed.");
            }

            if (spellHarmIs == null)
                return null;

            try
            {
                return (bool)spellHarmIs.Invoke(null, new object[] { victim, dinfo });
            }
            catch (Exception exception)
            {
                spellHarmIs = null;
                LogApiWarning("Mana Odyssey damage detection failed; damage will be allowed. " + exception.GetBaseException());
                return null;
            }
        }

        private static void LogApiWarning(string message)
        {
            if (apiWarningLogged)
                return;
            apiWarningLogged = true;
            Log.Warning("[Mana Resource Preserver] " + message);
        }
    }
}

