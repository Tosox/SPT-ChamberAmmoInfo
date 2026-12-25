using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using Tosox.ChamberAmmoInfo.Helpers;

namespace Tosox.ChamberAmmoInfo.Patches
{
    internal class CheckWeaponChamberPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(Player.FirearmController.Idling),
                nameof(Player.FirearmController.Idling.CheckChamber)
            );
        }

        [PatchPrefix]
        public static void PatchPrefix(Player.FirearmController.Idling __instance, ref bool __state)
        {
            __state = false;

            if (!__instance.Player.IsYourPlayer)
                return;

            var weapon = __instance.Weapon;
            __state = (weapon.MalfState.State == Weapon.EMalfunctionState.None);
        }

        [PatchPostfix]
        public static void PatchPostfix(Player.FirearmController.Idling __instance, bool __result, bool __state)
        {
            if (!__instance.Player.IsYourPlayer || !__result || !__state)
                return;

            var weapon = __instance.Weapon;

            string details;
            if (weapon.HasChambers)
            {
                details = AmmoDetailsHelper.JoinChambers(weapon.Chambers);
            }
            else
            {
                // Exclude weapons with no chamber and magazine like signal flares
                if (weapon.GetMagazineSlot() == null)
                    return;

                var lastCartridge = weapon.GetCurrentMagazine()?.Cartridges?.Last as Ammo;
                details = lastCartridge?.Name.Localized() ?? "Empty".Localized();
            }

            AmmoDetailsHelper.Show(details);
        }
    }
}
