using System;
using BepInEx;
using HarmonyLib;
using TMPro;

namespace ItemsLeft
{
    [BepInPlugin(Guid, "ItemsLeft", Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Guid = "fr.romaindurand.itemsleft";
        private const string Version = "1.0.2";

        private Harmony harmony;

        private void Awake()
        {
            harmony = new Harmony(Guid);
            harmony.PatchAll();
            Logger.LogInfo($"ItemsLeft {Version} chargé ({Guid}).");
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }

        [HarmonyPatch(typeof(Hud), "SetupPieceInfo")]
        private static class PieceInfoPatch
        {
            private static void Postfix(Hud __instance, Piece __0)
            {
                Piece piece = __0;
                Player player = Player.m_localPlayer;
                if (piece == null || player == null)
                    return;

                Inventory inventory = player.GetInventory();
                int materialSlots = Math.Min(piece.m_resources.Length, __instance.m_requirementItems.Length);
                for (int i = 0; i < materialSlots; i++)
                {
                    Piece.Requirement requirement = piece.m_resources[i];
                    ItemDrop item = requirement.m_resItem;
                    if (item == null)
                        continue;

                    int required = requirement.GetAmount(0);
                    if (required <= 0)
                        continue;

                    TMP_Text amount = __instance.m_requirementItems[i].transform.Find("res_amount").GetComponent<TMP_Text>();
                    int owned = inventory.CountItems(item.m_itemData.m_shared.m_name, -1, true);
                    amount.text = $"{owned}/{required}";
                }
            }
        }
    }
}
