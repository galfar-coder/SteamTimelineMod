using HarmonyLib;

namespace TimelineMod.Patches;

[HarmonyPatch(typeof(ENT_Player))]
public static class PlayerPatches
{
    [HarmonyPatch("AddPerk")]
    [HarmonyPostfix]
    public static void AddPerkPatch(ENT_Player __instance, Perk perk, int stackAmount, bool firstTime)
    {
        if (firstTime) SteamTimelineHelper.AddPoint("Perk Added", $"{perk.title}", SteamTimelineHelper.Icons.Gem);
    }
}