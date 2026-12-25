using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System.Collections.Generic;

namespace Tosox.ChamberAmmoInfo.Helpers
{
    internal class AmmoDetailsHelper
    {
        internal static void Show(string details)
        {
            if (string.IsNullOrEmpty(details))
                return;

            var battleUIScreen = CommonUI.Instance?.EftBattleUIScreen;
            if (battleUIScreen == null)
                return;

            var screenController = battleUIScreen.ScreenController;
            var ammoCountPanel = battleUIScreen._ammoCountPanel;
            if (screenController == null || ammoCountPanel == null)
                return;

            if (screenController.AzimuthActive)
                battleUIScreen.HideAzimuth();

            ammoCountPanel.Show(null, details);
        }

        internal static string JoinChambers(Il2CppReferenceArray<Slot> chambers)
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
