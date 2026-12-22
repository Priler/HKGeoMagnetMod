using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("hollowknight.mod.hkgeomagnetmod", "HK Geo Magnet", "1.0.2")]
public class HKGeoMagnetMod : BaseUnityPlugin
{
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo("Plugin loaded and initialized.");

        Harmony.CreateAndPatchAll(typeof(HKGeoMagnetMod), null);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameManager), "GetPlayerDataBool")]
    private static void GetPlayerDataBoolPostfix(GameManager __instance, string boolName, ref bool __result)
    {
        if (boolName != "equippedCharm_1") return;
        if (__instance.playerData.atBench || !__instance.playerData.gotCharm_1) return;

        // Enable Gathering Swarm without changing the saved charm loadout.
        __result = true;
    }

    internal new static ManualLogSource Logger;
}