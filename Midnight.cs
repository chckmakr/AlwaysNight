using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace AlwaysNight
{
    /// <summary>
    /// Makes the world always look like midnight. The game's real clock keeps running underneath,
    /// because it also decides things other players share, such as which critters spawn.
    /// </summary>
    internal static class Midnight
    {
        // The game's slots: night, sunrise x2, 10am, noon, 3pm, sunset x2, night, night (then lightning, which is not a time).
        public const int Slot = 9;

        /// <summary>How far through the day midnight is, from 0 to 1. It is in the middle of the night slots.</summary>
        public const float DayProgress = 0.92f;

        public static void Apply(Harmony harmony)
        {
            harmony.PatchAll(typeof(SkyAndLightmaps));
            harmony.PatchAll(typeof(Moon));
            harmony.PatchAll(typeof(SkyDome));
            harmony.PatchAll(typeof(Scenery));
        }

        /// <summary>The sky and baked lighting, which the game always fades from one slot to another.</summary>
        [HarmonyPatch]
        private static class SkyAndLightmaps
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                var slots = new[] { typeof(int), typeof(int) };
                yield return AccessTools.Method(typeof(BetterDayNightManager), "ChangeMaps", slots);
                yield return AccessTools.Method(typeof(BetterDayNightManager), "PopulateAllLightmaps", slots);
            }

            private static void Prefix(ref int fromIndex, ref int toIndex)
            {
                // Anything past the times of day is the lightning flash, so leave that alone.
                if (fromIndex < BetterDayNightManager.TIME_OF_DAY_COUNT) fromIndex = Slot;
                if (toIndex < BetterDayNightManager.TIME_OF_DAY_COUNT) toIndex = Slot;
            }
        }

        /// <summary>The moon's position, and shaders that follow the time of day.</summary>
        [HarmonyPatch(typeof(BetterDayNightManager), nameof(BetterDayNightManager.NormalizedTimeOfDay), MethodType.Getter)]
        private static class Moon
        {
            private static void Postfix(ref float __result) => __result = DayProgress;
        }

        /// <summary>Areas that have their own sky dome.</summary>
        [HarmonyPatch(typeof(SkyboxController), "UpdateTime")]
        private static class SkyDome
        {
            private static void Postfix(ref float ____currentTime) => ____currentTime = DayProgress;
        }

        /// <summary>Campfires, ambient sounds and terrain light read the clock directly, so show them midnight while they do.</summary>
        [HarmonyPatch]
        private static class Scenery
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                yield return AccessTools.Method(typeof(Campfire), nameof(Campfire.SliceUpdate));
                yield return AccessTools.Method(typeof(TimeOfDayDependentAudio), "UpdateTimeOfDay");
                yield return AccessTools.Method(typeof(VoxelMaterialManager), "Update");
            }

            private static readonly MethodInfo setName =
                AccessTools.PropertySetter(typeof(BetterDayNightManager), nameof(BetterDayNightManager.currentTimeOfDay));
            private static readonly System.Action<BetterDayNightManager, string> SetName =
                AccessTools.MethodDelegate<System.Action<BetterDayNightManager, string>>(setName);

            // First in and last out, so another mod that does the same cannot restore the wrong time.
            [HarmonyPriority(Priority.First)]
            private static void Prefix(out (BetterDayNightManager clock, int slot, string name) __state)
            {
                BetterDayNightManager clock = BetterDayNightManager.instance;
                __state = default;
                if (clock == null) return;

                __state = (clock, clock.currentTimeIndex, clock.currentTimeOfDay);
                clock.currentTimeIndex = Slot;
                SetName(clock, clock.dayNightLightmapNames[Slot]);
            }

            // A finalizer runs even if the game's method throws, so the real clock is always put back.
            [HarmonyPriority(Priority.Last)]
            private static void Finalizer((BetterDayNightManager clock, int slot, string name) __state)
            {
                if (__state.clock == null) return;
                __state.clock.currentTimeIndex = __state.slot;
                SetName(__state.clock, __state.name);
            }
        }
    }
}
