using BepInEx;
using BepInEx.Unity.IL2CPP;
using Tosox.ChamberAmmoInfo.Patches;

namespace Tosox.ChamberAmmoInfo
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            new CheckWeaponChamberPatch().Enable();
            new CheckUnderbarrelChamberPatch().Enable();

            Log.LogInfo("Plugin loaded successfully");
        }
    }
}
