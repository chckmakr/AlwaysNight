using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace AlwaysNight
{
    /// <summary>Keeps the game at midnight and removes its 144 FPS cap. Only you see it.</summary>
    [BepInPlugin("cole.alwaysnight", "Always Night", "1.0.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            var harmony = new Harmony(Info.Metadata.GUID);
            Midnight.Apply(harmony);
            harmony.PatchAll(typeof(FpsUnlocker));
            Logger.LogInfo("Time is locked to midnight");
        }
    }

    /// <summary>
    /// The game sets its frame cap in GorillaTagger.LateUpdate, so this clears it straight afterwards.
    /// The physics step stays as the game set it, so movement physics is not sped up. In a headset
    /// SteamVR paces the frames instead, and no mod setting can go past the headset's refresh rate.
    /// </summary>
    [HarmonyPatch(typeof(GorillaTagger), "LateUpdate")]
    internal static class FpsUnlocker
    {
        private const int Unlimited = -1;

        private static void Postfix()
        {
            if (Application.targetFrameRate != Unlimited)
            {
                Plugin.Log.LogInfo($"Removed the {Application.targetFrameRate} FPS cap");
                Application.targetFrameRate = Unlimited;
            }
            if (QualitySettings.vSyncCount != 0) QualitySettings.vSyncCount = 0;
        }
    }
}
