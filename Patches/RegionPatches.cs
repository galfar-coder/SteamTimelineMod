using System;
using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine;

namespace TimelineMod.Patches;


// We store the last known region so we only send an update to Steam when it actually changes
public static class RegionDataKeeper
{
    public static string LastRegion = "";
    public static string LastSubRegion = "";
}

[HarmonyPatch(typeof(UT_TextScrawl))]
public class TextScrawlerPatches
{
    private static string[] doorDialogues =
    {
        "GO IN GO IN GO IN GO IN GO IN",
        "DREAMS DREAMS DREAMS DREAMS",
        "THINK OF ALL YOU COULD HAVE",
        "POWER BEYOND ALL UNDERSTANDING",
        "GO IN GO IN GO IN GO IN",
        "WE HAVE FOUND YOU, JOIN US AND WITNESS TRUE STRENGTH",
        "A GIFT A GIFT A GIFT A GIFT A GIFT",
        "WE FOUND YOU WE FOUND YOU WE FOUND YOU"
    };
    
    
    public static void TriggerMilestone(string text)
    {
        SteamTimelineHelper.AddPoint("Milestone Reached", text, SteamTimelineHelper.Icons.Ribbon);
    }
    
    [HarmonyPatch("ShowText")]
    [HarmonyPostfix]
    public static void ShowText(UT_TextScrawl __instance, string s)
    {
        if (string.IsNullOrEmpty(s)) return;
        
        // Strip of XML Tags
        string cleanText = Regex.Replace(s, "<.*?>", string.Empty).Trim();
        
        // Check if it's a milestone
        if (cleanText.ToLower().Contains("climbed") && cleanText.ToLower().Contains("meters"))
        {
            int.TryParse(cleanText.Split(" ")[1], out int meters);
            
            // Scaling with distance traveled
            if (meters <= 1000)
            {
                if (meters % 250 == 0) TriggerMilestone(cleanText);
                
            } else if (meters <= 10_000)
            {
                if (meters % 500 == 0) TriggerMilestone(cleanText);
            }
            else
            {
                if (meters % 1000 == 0) TriggerMilestone(cleanText);
            }
            
            return;
        }
        
        // Process Regions and SubRegions

        string[] lines = cleanText.Split(["\n", "\r"], StringSplitOptions.RemoveEmptyEntries);

        // Skip if blank text
        if (lines.Length <= 0) return;
        
        // Region
        string currentRegion = lines[0].Trim();
            
        // SubRegion if exists, otherwise blank(when ?)
        string currentSubRegion = lines.Length > 1 ? lines[1].Trim() : "";

        if (currentRegion != RegionDataKeeper.LastRegion || currentSubRegion != RegionDataKeeper.LastSubRegion)
        {
            RegionDataKeeper.LastRegion = currentRegion;
            RegionDataKeeper.LastSubRegion = currentSubRegion;
            
            // Update text on recording
            SteamTimelineHelper.UpdateRegionState(currentRegion, currentSubRegion);
            
            // Add Marker when entering a new zone!
            string description = string.IsNullOrEmpty(currentSubRegion) ? currentRegion : currentSubRegion;

            bool isDoor = false;
            foreach (var dia in doorDialogues)
            {
                if (description.Contains(dia))
                {
                    isDoor = true;
                    break;
                }
            }

            if (isDoor)
            {
                SteamTimelineHelper.AddPoint("New Area", description, SteamTimelineHelper.Icons.View);
                return;
            }
            
            SteamTimelineHelper.AddPoint("New Area", description);
        }
    }
}