using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Lilly.UniversalTransportPacking.Utilities;

namespace Lilly.UniversalTransportPacking.Patches
{
    [HarmonyPatch(typeof(Dialog_FormCaravan), "DoBottomButtons")]
    internal static class DialogFormCaravanPatch
    {
        private const float VanillaButtonWidth = 160f;
        private const float VanillaButtonGap = 8.5f;
        private const float ButtonSideGap = 6f;

        private static readonly FieldInfo TransferablesField =
            AccessTools.Field(typeof(Dialog_FormCaravan), "transferables");

        private static readonly FieldInfo AutoSelectTravelSuppliesField =
            AccessTools.Field(typeof(Dialog_FormCaravan), "autoSelectTravelSupplies");

        private static readonly FieldInfo TravelSuppliesTransferField =
            AccessTools.Field(typeof(Dialog_FormCaravan), "travelSuppliesTransfer");

        private static readonly MethodInfo NotifyTransferablesChangedMethod =
            AccessTools.Method(typeof(Dialog_FormCaravan), "Notify_TransferablesChanged");

        private static void Postfix(Dialog_FormCaravan __instance, Rect rect)
        {
            // Place the two new controls in the gaps around the vanilla Reset,
            // Change Route and Send controls. Keep a safety margin on both sides.
            float resetX = rect.width / 2f - VanillaButtonWidth - VanillaButtonGap;
            float routeX = rect.width / 2f + VanillaButtonGap;
            float sendX = rect.width - VanillaButtonWidth;

            float firstX = VanillaButtonWidth + ButtonSideGap;
            float firstWidth = resetX - ButtonSideGap - firstX;

            float secondX = routeX + VanillaButtonWidth + ButtonSideGap;
            float secondWidth = sendX - ButtonSideGap - secondX;

            float buttonWidth = Mathf.Min(firstWidth, secondWidth);
            if (buttonWidth < 108f)
            {
                return;
            }

            TransferableSelectionUtility.DrawButtons(
                rect,
                firstX,
                secondX,
                buttonWidth,
                selectPawns => SelectMaximum(__instance, selectPawns));
        }

        private static void SelectMaximum(Dialog_FormCaravan dialog, bool selectPawns)
        {
            List<TransferableOneWay> transferables =
                TransferableSelectionUtility.GetTransferables(
                    dialog, TransferablesField, nameof(Dialog_FormCaravan));

            if (transferables == null)
            {
                return;
            }

            if (AutoSelectTravelSuppliesField == null ||
                TravelSuppliesTransferField == null ||
                NotifyTransferablesChangedMethod == null)
            {
                Log.ErrorOnce(
                    "[Lilly Universal Transport Packing] One or more Dialog_FormCaravan update members were not found.",
                    74311004);
                return;
            }

            // Automatic supply selection can recalculate item counts after pawn selection.
            // Turn it off so the two bulk buttons remain category-specific.
            AutoSelectTravelSuppliesField.SetValue(dialog, false);

            var travelSuppliesTransfer =
                TravelSuppliesTransferField.GetValue(dialog) as TransferableOneWayWidget;
            if (travelSuppliesTransfer != null)
            {
                travelSuppliesTransfer.readOnly = false;
            }

            TransferableSelectionUtility.SelectMaximum(transferables, selectPawns);
            NotifyTransferablesChangedMethod.Invoke(dialog, null);
        }
    }
}
