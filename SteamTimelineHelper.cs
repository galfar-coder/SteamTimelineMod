using System;
using Steamworks;
using TimelineMod.Patches;

namespace TimelineMod;

public static class SteamTimelineHelper
{
    public static class Icons
    {
        public const string Marker = "steam_marker";
        public const string Achievement = "steam_achievement";
        public const string Attack = "steam_attack";
        public const string Bolt = "steam_bolt";
        public const string Bookmark = "steam_bookmark";
        public const string Bug = "steam_bug";
        public const string Cart = "steam_cart";
        public const string Caution = "steam_caution";
        public const string Chat = "steam_chat";
        public const string Checkmark = "steam_checkmark";
        public const string Chest = "steam_chest";
        public const string Circle = "steam_circle";
        public const string Combat = "steam_combat";
        public const string Completed = "steam_completed";
        public const string Crown = "steam_crown";
        public const string Death = "steam_death";
        public const string Defend = "steam_defend";
        public const string Diamond = "steam_diamond";
        public const string Edit = "steam_edit";
        public const string Effect = "steam_effect";
        public const string Explosion = "steam_explosion";
        public const string Fix = "steam_fix";
        public const string Flag = "steam_flag";
        public const string Gem = "steam_gem";
        public const string Group = "steam_group";
        public const string Heart = "steam_heart";
        public const string Info = "steam_info";
        public const string Invalid = "steam_invalid";
        public const string Minus = "steam_minus";
        public const string Pair = "steam_pair";
        public const string Person = "steam_person";
        public const string Plus = "steam_plus";
        public const string Purchase = "steam_purchase";
        public const string Question = "steam_question";
        public const string Ribbon = "steam_ribbon";
        public const string Screenshot = "steam_screenshot";
        public const string Scroll = "steam_scroll";
        public const string Square = "steam_square";
        public const string Star = "steam_star";
        public const string Starburst = "steam_starburst";
        public const string Timer = "steam_timer";
        public const string Transfer = "steam_transfer";
        public const string Triangle = "steam_triangle";
        public const string Trophy = "steam_trophy";
        public const string View = "steam_view";
        public const string X = "steam_x";
    }
    
    /// <summary>
    /// Adds an instant point/marker to the Steam Game Recording Timeline.
    /// </summary>
    /// <param name="title">Short title of the event (e.g. "Boss Defeated")</param>
    /// <param name="description">Longer description (e.g. "You killed the Dragon")</param>
    /// <param name="icon">The icon to use (use SteamTimelineHelper.Icons)</param>
    /// <param name="offsetSeconds">Time offset (0 is exactly now, -5.0f means it happened 5 seconds ago)</param>
    public static void AddPoint(string title, string description, string icon = Icons.Marker, float offsetSeconds = 0f)
    {
        // 1. Safety check: Ensure Steam is actively running and connected
        if (!SteamClient.IsValid) return;

        try
        {
            // 2. Add the event to the timeline
            SteamTimeline.AddInstantaneousTimelineEvent(
                title,
                description,
                icon,
                0, // Priority (0 is default)
                offsetSeconds,
                TimelineEventClipPriority.Standard
            );
            
            LogManager.Debug($"Added Steam Timeline Point: {title}");
        }
        catch (Exception ex)
        {
            // 3. Catch errors so a Steamworks failure doesn't crash the game's actual function
            LogManager.Error($"Failed to send timeline event '{title}': {ex.Message}");
        }
    }

    /// <summary>
    /// Optional: Changes the text on the timeline itself for a duration (e.g., "In a Boss Fight")
    /// </summary>
    public static void SetState(string description, float offsetSeconds = 0f)
    {
        if (!SteamClient.IsValid) return;
        try { SteamTimeline.SetTimelineTooltip(description, offsetSeconds); }
        catch { /**/ }
    }
    
    /// <summary>
    /// Starts a new recording "Slice/Row". Call this when a new Run begins.
    /// </summary>
    public static void StartNewRun()
    {
        if (!SteamClient.IsValid) return;
        try
        {
            // This visually separates the previous climb from the new one in the Steam UI
            SteamTimeline.StartGamePhase();
            string phaseID = $"run_{DateTime.Now.Ticks.ToString()}";
            SteamTimeline.SetGamePhaseId(phaseID);
            LogManager.Debug("Started new Steam Timeline Game Phase (New Run)");
        }
        catch (Exception ex) { LogManager.Error($"Timeline Phase Error: {ex.Message}"); }
    }
    
    /// <summary>
    /// Ends the current recording phase. Call this when returning to the main menu.
    /// </summary>
    public static void EndRun()
    {
        if (!SteamClient.IsValid) return;
        try
        {
            SteamTimeline.EndGamePhase();
            ClearAllStates();
            LogManager.Debug($"Ended Steam Timeline Game Phase (End Run)");
        } 
        catch { /**/ }
    }

    /// <summary>
    /// Updates the Timeline text so the player knows exactly where they are in SUB-STRUCTURE 17.
    /// </summary>
    /// <param name="region">e.g., "Pipeworks"</param>
    /// <param name="subRegion">e.g., "Expulsion Chute"</param>
    /// <param name="offset">When this happened, 0 = now</param>
    public static void UpdateRegionState(string region, string subRegion, float offset = 0.0f)
    {
        if (!SteamClient.IsValid) return;
        try
        {
            string stateText = $"Region: {region}";
            if (!string.IsNullOrEmpty(subRegion))
            {
                stateText += $" - {subRegion}";
            }

            // Sets the tooltip for the current timeline position
            SteamTimeline.SetTimelineTooltip(stateText, offset);
            LogManager.Debug($"Timeline Region Updated: {stateText}");
        }
        catch (Exception ex) { LogManager.Error($"Timeline State Error: {ex.Message}"); }
    }

    public static void ClearAllStates()
    {
        if (!SteamClient.IsValid) return;

        try
        {
            SteamTimeline.SetTimelineTooltip("", 0);
            
            RegionDataKeeper.LastRegion = "";
            RegionDataKeeper.LastSubRegion = "";
            
            LogManager.Debug("All Steam Timeline Regions Cleared");
        }
        catch { /**/ }
    }
}