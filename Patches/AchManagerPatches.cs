using HarmonyLib;

namespace TimelineMod.Patches;

[HarmonyPatch(typeof(CL_AchievementManager))]
public class AchManagerPatches
{
    [HarmonyPatch("ShowAchievement")]
    [HarmonyPostfix]
    public static void ShowAchievement(CL_AchievementManager __instance, string announceText)
    {
        SteamTimelineHelper.AddPoint("Achievement", announceText, SteamTimelineHelper.Icons.Achievement);
    }
}