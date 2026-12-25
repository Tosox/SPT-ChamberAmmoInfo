using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using Tosox.ChamberAmmoInfo.Helpers;

namespace Tosox.ChamberAmmoInfo.Patches
{
    internal class CheckUnderbarrelChamberPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(Player.FirearmController.LauncherIdling),
                nameof(Player.FirearmController.LauncherIdling.CheckChamber)
            );
        }

        [PatchPostfix]
        public static void PatchPostfix(Player.FirearmController.LauncherIdling __instance, bool __result)
        {
            if (!__instance.Player.IsYourPlayer || !__result)
                return;

            var launcher = __instance._launcher;
            var details = AmmoDetailsHelper.JoinChambers(launcher.Chambers);

            AmmoDetailsHelper.Show(details);
        }
    }
}
