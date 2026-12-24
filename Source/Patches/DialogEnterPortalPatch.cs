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
        private const string LegacyPackageId = "lilly.ancienthatchpacking";
        private static readonly FieldInfo TransferablesField = AccessTools.Field(typeof(Dialog_EnterPortal), "transferables");

        private static void Postfix(Dialog_EnterPortal __instance, Rect rect)
        {
            if (TransferableSelectionUtility.IsModLoaded(LegacyPackageId)) return;
            TransferableSelectionUtility.DrawBetweenResetAndAccept(rect, action => Execute(__instance, action));
        }

        [HarmonyPatch(typeof(Dialog_EnterPortal), "DoWindowContents")]
        private static class SortButtonPatch
        {
            private static void Postfix(Dialog_EnterPortal __instance, Rect inRect)
            {
                var list = TransferableSelectionUtility.GetTransferables(__instance, TransferablesField, nameof(Dialog_EnterPortal));
                TransferableSelectionUtility.DrawSortButton(inRect, list);
            }
        }

        private static void Execute(Dialog_EnterPortal dialog, int action)
        {
            var list = TransferableSelectionUtility.GetTransferables(dialog, TransferablesField, nameof(Dialog_EnterPortal));
            if (list == null) return;
            if (action == 0) TransferableSelectionUtility.SelectMaximum(list, true);
            else if (action == 1) TransferableSelectionUtility.SelectMaximum(list, false);
            else if (action == 2) TransferableSelectionUtility.SelectPawnCount(list);
            // Ancient portals do not expose a mass capacity, so the mass-fill action is intentionally a no-op.
        }
    }
}