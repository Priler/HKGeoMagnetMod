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

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameManager), "GetPlayerDataBool")]
    private static void GetPlayerDataBoolPrefix(GameManager __instance, string boolName)
    {
        if (__instance.playerData.atBench) return;
        if (boolName != "equippedCharm_1") return;
        if (!__instance.playerData.gotCharm_1) return; // player must have Gathering Swarm in their inventory
        if (__instance.playerData.equippedCharm_1) return; // already equipped

        // Logger.LogInfo("Activating Geo magnet ...");

        equippedCharm_1__og_value = __instance.playerData.equippedCharm_1;
        __instance.playerData.SetBool("equippedCharm_1", true);
        magnetActivated = true;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameManager), "GetPlayerDataBool")]
    private static void GetPlayerDataBoolPostfix(GameManager __instance, string boolName)
    {
        if (__instance.playerData.atBench) return;
        if (boolName != "equippedCharm_1") return;
        if (!__instance.playerData.gotCharm_1) return; // player must have Gathering Swarm in their inventory
        if (__instance.playerData.equippedCharm_1) return; // already equipped
        if (!magnetActivated) return;

        __instance.playerData.SetBool("equippedCharm_1", equippedCharm_1__og_value); // revert OG value
        magnetActivated = false;
    }

    static bool magnetActivated = false;
    static bool equippedCharm_1__og_value = false;
    internal new static ManualLogSource Logger;
}