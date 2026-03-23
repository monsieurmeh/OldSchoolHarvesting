using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;
using System.Reflection;

[assembly: AssemblyTitle("OldSchoolHarvesting")]
[assembly: AssemblyCopyright("MonsieurMeh")]
[assembly: AssemblyVersion("1.0.0")]
[assembly: AssemblyFileVersion("1.0.0")]
[assembly: MelonInfo(typeof(OldSchoolHarvesting.Main), "OldSchoolHarvesting", "1.0.0", "MonsieurMeh", null)]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace OldSchoolHarvesting;

internal class Main : MelonMod
{
    internal static bool sIsHarvesting;
    internal static bool sIsQuartering;
    internal static float sProgress;


    public override void OnGUI() => HarvestingGUI.OnGui(sIsHarvesting, sIsQuartering, sProgress);


    private static void ClearState()
    {
        sIsHarvesting = false;
        sIsQuartering = false;
        sProgress = 0f;
    }


    #region Patches

    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.LoadAndPlayTimeline))]
    internal static class SuppressTimeline
    {
        internal static bool Prefix() => false;
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.PlayIntroTimeline))]
    internal static class SuppressIntroTimeline
    {
        internal static bool Prefix() => false;
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.StartHarvest))]
    internal static class StartHarvest_Patch
    {
        internal static void Prefix(ref string harvestAudio)
        {
            harvestAudio = string.Empty;
            sIsHarvesting = true;
            sProgress = 0f;
        }
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.StartQuarter))]
    internal static class StartQuarter_Patch
    {
        internal static void Prefix(ref string quarterAudio)
        {
            quarterAudio = string.Empty;
            sIsQuartering = true;
            sProgress = 0f;
        }
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.UpdateHarvest))]
    internal static class UpdateHarvest_Patch
    {
        internal static void Postfix(Panel_BodyHarvest __instance)
        {
            if (__instance.m_TotalHarvestTimeSeconds > 0f)
                sProgress = __instance.m_HarvestTimeSeconds / __instance.m_TotalHarvestTimeSeconds;
        }
    }

    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.UpdateQuarter))]
    internal static class UpdateQuarter_Patch
    {
        internal static void Postfix(Panel_BodyHarvest __instance)
        {
            if (__instance.m_TotalHarvestTimeSeconds > 0f)
                sProgress = __instance.m_HarvestTimeSeconds / __instance.m_TotalHarvestTimeSeconds;
        }
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.HarvestSuccessful))]
    internal static class HarvestSuccessful_Patch
    {
        internal static void Postfix() => ClearState();
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.QuarterSuccessful))]
    internal static class QuarterSuccessful_Patch
    {
        internal static void Postfix() => ClearState();
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.OnCancel))]
    internal static class OnCancel_Patch
    {
        internal static void Postfix() => ClearState();
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.InterruptHarvest))]
    internal static class InterruptHarvest_Patch
    {
        internal static void Postfix() => ClearState();
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.InterruptQuarter))]
    internal static class InterruptQuarter_Patch
    {
        internal static void Postfix() => ClearState();
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.ExitBodyHarvestPanel))]
    internal static class Exit_Patch
    {
        internal static void Postfix() => ClearState();
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.GetHarvestAudio))]
    internal static class MuteHarvestAudio
    {
        internal static bool Prefix(ref string __result)
        {
            __result = string.Empty;
            return false;
        }
    }


    [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.GetQuarterAudio))]
    internal static class MuteQuarterAudio
    {
        internal static bool Prefix(ref string __result)
        {
            __result = string.Empty;
            return false;
        }
    }

    #endregion
}
