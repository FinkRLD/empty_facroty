using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace EmptyFactory
{
    [BepInPlugin("com.nuclearoption.empty_facroty", "empty_facroty", "1.0.0")]
    public sealed class EmptyFactoryPlugin : BaseUnityPlugin
    {
        private void Awake()
        {
            new Harmony(Info.Metadata.GUID).PatchAll(typeof(EmptyFactoryPlugin).Assembly);
            Logger.LogInfo("Factory production disabled (None).");
        }
    }

    [HarmonyPatch]
    internal static class FactoryProductionPatch
    {
        [HarmonyTargetMethods]
        private static IEnumerable<MethodBase> TargetMethods()
        {
            // The mission-options overload delegates to this overload.
            yield return AccessTools.DeclaredMethod(typeof(Factory), nameof(Factory.SetFactory), new[] { typeof(string), typeof(float) });
            // Block production callbacks as well as normal factory setup.
            yield return AccessTools.DeclaredMethod(typeof(Factory), "ProduceUnit", Type.EmptyTypes);
            yield return AccessTools.DeclaredMethod(typeof(Factory), "ProduceWarhead", Type.EmptyTypes);
        }

        [HarmonyPrefix, HarmonyPriority(Priority.First)]
        private static bool Prefix(Factory __instance)
        {
            DisableProduction(__instance);
            return false;
        }

        internal static void DisableProduction(Factory factory)
        {
            factory.NetworkproductionUnit = null;
            // A null unit with a positive interval would count as warhead production.
            factory.NetworkproductionInterval = 0f;
        }
    }

    [HarmonyPatch(typeof(Building), "OnStartServer")]
    internal static class BuildingOnStartServerPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Building __instance)
        {
            // Clear prefab defaults even if the mission did not pass factory options.
            if (__instance.TryGetComponent<Factory>(out var factory))
                FactoryProductionPatch.DisableProduction(factory);
        }
    }
}
