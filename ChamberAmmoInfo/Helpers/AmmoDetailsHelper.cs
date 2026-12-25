using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using System.Collections.Generic;

namespace Tosox.ChamberAmmoInfo.Helpers
{
    internal class AmmoDetailsHelper
    {
        private static AccessTools.FieldRef<EftBattleUIScreen, IBattleUIScreenController> _screenControllerRef;
        private static AccessTools.FieldRef<EftBattleUIScreen, AmmoCountPanel> _ammoCountPanelRef;

        internal static void Show(string details)
        {
            if (string.IsNullOrEmpty(details))
                return;

            var battleUIScreen = CommonUI.Instance?.EftBattleUIScreen;
            if (battleUIScreen == null)
                return;

            if (_screenControllerRef == null)
                _screenControllerRef = AccessTools.FieldRefAccess<EftBattleUIScreen, IBattleUIScreenController>("ScreenController");
            if (_ammoCountPanelRef == null)
                _ammoCountPanelRef = AccessTools.FieldRefAccess<EftBattleUIScreen, AmmoCountPanel>("_ammoCountPanel");

            var screenController = _screenControllerRef(battleUIScreen);
            var ammoCountPanel = _ammoCountPanelRef(battleUIScreen);
            if (screenController == null || ammoCountPanel == null)
                return;

            if (screenController.AzimuthActive)
                battleUIScreen.HideAzimuth();

            ammoCountPanel.Show(null, details);
        }

        internal static string JoinChambers(Slot[] chambers)
        {
            if (chambers == null || chambers.Length == 0)
                return string.Empty;

            var cartridgeDetails = new List<string>();
            foreach (var chamber in chambers)
            {
                var ammoItem = chamber.ContainedItem as Ammo;
                var ammoName = ammoItem?.Name.Localized();
                cartridgeDetails.Add(string.IsNullOrEmpty(ammoName) ? "Empty".Localized() : ammoName);
            }

            return cartridgeDetails.Count > 0
                    ? string.Join("\n", cartridgeDetails)
                    : string.Empty;
        }
    }
}
