using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Lilly.UniversalTransportPacking.Utilities;

namespace Lilly.UniversalTransportPacking.Patches
{
    [HarmonyPatch(typeof(Dialog_EnterPortal), "DoBottomButtons")]
    internal static class DialogEnterPortalPatch
    {
        private const string LegacyAncientHatchPackingPackageId = "lilly.ancienthatchpacking";

        private static readonly FieldInfo TransferablesField =
            AccessTools.Field(typeof(Dialog_EnterPortal), "transferables");

        private static void Postfix(Dialog_EnterPortal __instance, Rect rect)
        {
            // The older Ancient Hatch mod already draws these buttons in this dialog.
            if (TransferableSelectionUtility.IsModLoaded(LegacyAncientHatchPackingPackageId))
            {
                return;
            }

            TransferableSelectionUtility.DrawBetweenResetAndAccept(
                rect,
                selectPawns => SelectMaximum(__instance, selectPawns));
        }

        private static void SelectMaximum(Dialog_EnterPortal dialog, bool selectPawns)
        {
            List<TransferableOneWay> transferables =
                TransferableSelectionUtility.GetTransferables(
                    dialog, TransferablesField, nameof(Dialog_EnterPortal));

            TransferableSelectionUtility.SelectMaximum(transferables, selectPawns);
        }
    }
}
