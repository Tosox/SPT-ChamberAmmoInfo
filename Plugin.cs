using BepInEx;
using Tosox.ChamberAmmoInfo.Patches;

namespace Tosox.ChamberAmmoInfo
{
    [BepInPlugin("de.tosox.chamberammoinfo", PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        internal const string PluginName = "Chamber Ammo Info";
        internal const string PluginVersion = "1.1.0";
        internal const string PluginAuthor = "Tosox";
        internal const string PluginSource = "https://gitlab.com/Tosox/SPT-ChamberAmmoInfo";

        internal void Awake()
        {
            new CheckWeaponChamberPatch().Enable();
            new CheckUnderbarrelChamberPatch().Enable();

            Logger.LogInfo("Plugin loaded successfully");
        }
    }
}
