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
        private static readonly FieldInfo TransferablesField = AccessTools.Field(typeof(Dialog_FormCaravan), "transferables");
        private static readonly FieldInfo AutoSelectField = AccessTools.Field(typeof(Dialog_FormCaravan), "autoSelectTravelSupplies");
        private static readonly FieldInfo TravelTransferField = AccessTools.Field(typeof(Dialog_FormCaravan), "travelSuppliesTransfer");
        private static readonly MethodInfo NotifyChanged = AccessTools.Method(typeof(Dialog_FormCaravan), "Notify_TransferablesChanged");
        private static readonly PropertyInfo MassCapacity = AccessTools.Property(typeof(Dialog_FormCaravan), "MassCapacity");
        private static readonly PropertyInfo IgnoreInventoryMode = AccessTools.Property(typeof(Dialog_FormCaravan), "IgnoreInventoryMode");\n        private static readonly PropertyInfo AutoStripCorpses = AccessTools.Property(typeof(Dialog_FormCaravan), "AutoStripSpawnedCorpses");

        private static void Postfix(Dialog_FormCaravan __instance, Rect rect)
        {
            float resetX = rect.width / 2f - 168.5f;
            float routeX = rect.width / 2f + 168.5f;
            float firstX = 166f;
            float secondX = routeX + 166f;
            float width = Mathf.Min(resetX - firstX - 6f, rect.width - 160f - secondX - 82f);
            if (width < 75f) return;
            TransferableSelectionUtility.DrawButtons(rect, firstX, secondX, width, action => Execute(__instance, action));\n            TransferableSelectionUtility.DrawSettingsButton(rect);
        }

        [HarmonyPatch(typeof(Dialog_FormCaravan), "DoWindowContents")]
        private static class SortButtonPatch
        {
            private static void Postfix(Dialog_FormCaravan __instance, Rect inRect)
            {
                var list = TransferableSelectionUtility.GetTransferables(__instance, TransferablesField, nameof(Dialog_FormCaravan));
                TransferableSelectionUtility.DrawSortButton(inRect, list);
            }
        }

        private static void Execute(Dialog_FormCaravan dialog, int action)
        {
            var list = TransferableSelectionUtility.GetTransferables(dialog, TransferablesField, nameof(Dialog_FormCaravan));
            if (list == null || AutoSelectField == null || TravelTransferField == null || NotifyChanged == null) return;
            AutoSelectField.SetValue(dialog, false);
            var travelWidget = TravelTransferField.GetValue(dialog) as TransferableOneWayWidget;\n            if (travelWidget != null) travelWidget.readOnly = false;
            if (action == 0) TransferableSelectionUtility.SelectMaximum(list, true);
            else if (action == 1) TransferableSelectionUtility.SelectMaximum(list, false);
            else if (action == 2) TransferableSelectionUtility.SelectPawnCount(list);
            else if (action == 3)
            {
                float capacity = (float)(MassCapacity?.GetValue(dialog) ?? 0f);
                TransferableSelectionUtility.FillItems(list, capacity, () => CollectionsMassCalculator.MassUsageTransferables(list, IgnoreInventoryMode == null ? IgnorePawnsInventoryMode.IgnoreIfAssignedToUnload : (IgnorePawnsInventoryMode)IgnoreInventoryMode.GetValue(dialog), false, (bool)(AutoStripCorpses?.GetValue(dialog) ?? false)));
            }
            NotifyChanged.Invoke(dialog, null);
        }
    }
}