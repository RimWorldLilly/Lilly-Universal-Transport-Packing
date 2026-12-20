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
        private const string LegacyPassengerShuttlePackingPackageId = "lilly.passengershuttlepacking";

        private static readonly FieldInfo TransportersField =
            AccessTools.Field(typeof(Dialog_LoadTransporters), "transporters");

        private static readonly FieldInfo TransferablesField =
            AccessTools.Field(typeof(Dialog_LoadTransporters), "transferables");

        private static readonly MethodInfo CountToTransferChangedMethod =
            AccessTools.Method(typeof(Dialog_LoadTransporters), "CountToTransferChanged");

        private static void Postfix(Dialog_LoadTransporters __instance, Rect rect)
        {
            // The older standalone mod already draws these buttons for passenger shuttles.
            // Keep this patch active for every other transporter, including ordinary pods.
            if (IsHandledByLegacyPassengerShuttlePacking(__instance))
            {
                return;
            }

            TransferableSelectionUtility.DrawBetweenResetAndAccept(
                rect,
                selectPawns => SelectMaximum(__instance, selectPawns));
        }

        private static bool IsHandledByLegacyPassengerShuttlePacking(Dialog_LoadTransporters dialog)
        {
            if (!TransferableSelectionUtility.IsModLoaded(LegacyPassengerShuttlePackingPackageId) ||
                dialog == null ||
                TransportersField == null)
            {
                return false;
            }

            var transporters = TransportersField.GetValue(dialog) as List<CompTransporter>;
            if (transporters == null || transporters.Count == 0)
            {
                return false;
            }

            CompTransporter firstTransporter = transporters[0];
            return firstTransporter != null &&
                   firstTransporter.parent != null &&
                   firstTransporter.parent.TryGetComp<CompShuttle>() != null;
        }

        private static void SelectMaximum(Dialog_LoadTransporters dialog, bool selectPawns)
        {
            List<TransferableOneWay> transferables =
                TransferableSelectionUtility.GetTransferables(
                    dialog, TransferablesField, nameof(Dialog_LoadTransporters));

            if (transferables == null)
            {
                return;
            }

            TransferableSelectionUtility.SelectMaximum(transferables, selectPawns);

            if (CountToTransferChangedMethod == null)
            {
                Log.ErrorOnce(
                    "[Lilly Universal Transport Packing] Dialog_LoadTransporters.CountToTransferChanged was not found.",
                    74311003);
                return;
            }

            CountToTransferChangedMethod.Invoke(dialog, null);
        }
    }
}
