using System.Collections;
using HarmonyLib;

namespace TimelineMod.Patches;

[HarmonyPatch(typeof(CL_GameManager))]
public class GameManagerPatches
{
    [HarmonyPatch("LoadIn")]
    [HarmonyPostfix]
    public static void StartPatch()
    {
        SteamTimelineHelper.StartNewRun();

        RegionDataKeeper.LastRegion = "";
        RegionDataKeeper.LastSubRegion = "";
    }
    
    [HarmonyPatch("EndGameSequence")]
    [HarmonyPostfix]
    public static void OnRunEnded(bool win)
    {
        if (win)
        {
            // If they beat the game, drop a massive victory marker!
            SteamTimelineHelper.AddPoint("Victory!", "You escaped (for now).", SteamTimelineHelper.Icons.Crown);
        }

        // Close the current "Slice" on the recording timeline
        SteamTimelineHelper.EndRun();
    }
    
    [HarmonyPatch("Die")]
    [HarmonyPostfix]
    public static void OnPlayerDie(CL_GameManager __instance, string type)
    {
        string deathText = "Unknown";
        
        if (CL_GameManager.gMan.deathTypes != null && CL_GameManager.gMan.deathTypes.Count > 0)
        {
            foreach (CL_GameManager.DeathType deathType in CL_GameManager.gMan.deathTypes)
            {
                if (type == deathType.name)
                {
                    deathText = deathType.deathText;
                    break;
                }
            }
        }
        
        // Check if the game started reviving the player
        if (__instance.IsReviving())
        {

            // Player died but has a save
            SteamTimelineHelper.AddPoint("Reviving", $"Death Reason: {deathText}", SteamTimelineHelper.Icons.Heart);

            // Own coroutine to ensure the player is revived!
            __instance.StartCoroutine(WaitForReviveToFinish(__instance));
        }
        else
        {
            // Player is perma dead
            SteamTimelineHelper.AddPoint("Perma Death", $"Death Reason: {deathText}", SteamTimelineHelper.Icons.Death);
            SteamTimelineHelper.EndRun();
        }
    }

    private static IEnumerator WaitForReviveToFinish(CL_GameManager gMan)
    {
        // We wait until IsReviving is false (player revived)
        while (gMan.IsReviving())
        {
            yield return null;
        }
        
        // Extra check to know the player is alive
        if (!CL_GameManager.isDead())
        {
            SteamTimelineHelper.AddPoint("Revived", "Wuckling as usual again.", SteamTimelineHelper.Icons.Defend);
            
            // Debating if this is a good idea, propably yes.
            SteamTimelineHelper.SetState("Recovering from death...");
        }
    }
}

[HarmonyPatch(typeof(UT_GameStateController))]
public class GameStateControllerPatches
{
    [HarmonyPatch("LoadMainMenu")]
    [HarmonyPostfix]
    public static void LoadMainMenuPatch(UT_GameStateController __instance)
    {
        SteamTimelineHelper.EndRun();
    }
}