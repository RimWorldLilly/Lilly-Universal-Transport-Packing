using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Lilly.UniversalTransportPacking.Utilities;

namespace Lilly.UniversalTransportPacking.Patches
{
    [HarmonyPatch(typeof(Dialog_LoadTransporters), "DoBottomButtons")]
    internal static class DialogLoadTransportersPatch
    {
        private const string LegacyPackageId = "lilly.passengershuttlepacking";
        private static readonly FieldInfo TransportersField = AccessTools.Field(typeof(Dialog_LoadTransporters), "transporters");
        private static readonly FieldInfo TransferablesField = AccessTools.Field(typeof(Dialog_LoadTransporters), "transferables");
        private static readonly MethodInfo CountChanged = AccessTools.Method(typeof(Dialog_LoadTransporters), "CountToTransferChanged");
        private static readonly PropertyInfo MassCapacity = AccessTools.Property(typeof(Dialog_LoadTransporters), "MassCapacity");
        private static readonly PropertyInfo MassUsage = AccessTools.Property(typeof(Dialog_LoadTransporters), "MassUsage");

        private static void Postfix(Dialog_LoadTransporters __instance, Rect rect)
        {
            if (TransferableSelectionUtility.IsModLoaded(LegacyPackageId))
            {
                var transporters = TransportersField?.GetValue(__instance) as List<CompTransporter>;
                if (transporters != null && transporters.Count > 0 && transporters[0].parent.TryGetComp<CompShuttle>() != null) return;
            }
            TransferableSelectionUtility.DrawBetweenResetAndAccept(rect, action => Execute(__instance, action));
        }

        [HarmonyPatch(typeof(Dialog_LoadTransporters), "DoWindowContents")]
        private static class SortButtonPatch
        {
            private static void Postfix(Dialog_LoadTransporters __instance, Rect inRect)
            {
                var list = TransferableSelectionUtility.GetTransferables(__instance, TransferablesField, nameof(Dialog_LoadTransporters));
                TransferableSelectionUtility.DrawSortButton(inRect, list);
            }
        }

        private static bool IncludePawnsMass(Dialog_LoadTransporters dialog)\n        {\n            var transporters = TransportersField?.GetValue(dialog) as List<CompTransporter>;\n            if (transporters == null || transporters.Count == 0) return true;\n            CompShuttle shuttle = transporters[0].parent.TryGetComp<CompShuttle>();\n            return shuttle == null || shuttle.requiredColonistCount == 0;\n        }\n\n        private static void Execute(Dialog_LoadTransporters dialog, int action)
        {
            var list = TransferableSelectionUtility.GetTransferables(dialog, TransferablesField, nameof(Dialog_LoadTransporters));
            if (list == null) return;
            if (action == 0) TransferableSelectionUtility.SelectMaximum(list, true);
            else if (action == 1) TransferableSelectionUtility.SelectMaximum(list, false);
            else if (action == 2) TransferableSelectionUtility.SelectPawnCount(list);
            else if (action == 3)
            {
                float capacity = (float)(MassCapacity?.GetValue(dialog) ?? 0f);
                TransferableSelectionUtility.FillItems(list, capacity, () => CollectionsMassCalculator.MassUsageTransferables(list, IgnorePawnsInventoryMode.IgnoreIfAssignedToUnload, IncludePawnsMass(dialog), false));
            }
            CountChanged?.Invoke(dialog, null);
        }
    }
}