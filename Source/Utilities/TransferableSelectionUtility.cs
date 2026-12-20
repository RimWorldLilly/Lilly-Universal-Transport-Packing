using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Lilly.UniversalTransportPacking.Utilities
{
    internal static class TransferableSelectionUtility
    {
        private const float ButtonHeight = 40f;
        private const float ButtonYFromBottom = 72f;
        private const float MinimumButtonWidth = 108f;
        private const float ButtonGap = 6f;

        internal static List<TransferableOneWay> GetTransferables(
            object dialog,
            FieldInfo transferablesField,
            string dialogName)
        {
            if (dialog == null || transferablesField == null)
            {
                Log.ErrorOnce(
                    "[Lilly Universal Transport Packing] Could not find the transferables field for " + dialogName + ".",
                    74311001);
                return null;
            }

            var transferables = transferablesField.GetValue(dialog) as List<TransferableOneWay>;
            if (transferables == null)
            {
                Log.ErrorOnce(
                    "[Lilly Universal Transport Packing] The transferables list was unavailable in " + dialogName + ".",
                    74311002);
            }

            return transferables;
        }

        internal static void DrawButtons(
            Rect rect,
            float firstX,
            float secondX,
            float buttonWidth,
            System.Action<bool> select)
        {
            if (select == null || buttonWidth < MinimumButtonWidth)
            {
                return;
            }

            float buttonY = rect.height - ButtonYFromBottom;
            var itemsRect = new Rect(firstX, buttonY, buttonWidth, ButtonHeight);
            var pawnsRect = new Rect(secondX, buttonY, buttonWidth, ButtonHeight);

            if (Widgets.ButtonText(
                    itemsRect,
                    "LillyUniversalTransportPacking_SelectAllItems".Translate(),
                    true, true, true, null))
            {
                select(false);
            }

            if (Widgets.ButtonText(
                    pawnsRect,
                    "LillyUniversalTransportPacking_SelectAllPawns".Translate(),
                    true, true, true, null))
            {
                select(true);
            }
        }

        internal static bool DrawBetweenResetAndAccept(
            Rect rect,
            System.Action<bool> select)
        {
            const float VanillaButtonWidth = 160f;
            float resetRight = rect.width / 2f + VanillaButtonWidth / 2f;
            float acceptLeft = rect.width - VanillaButtonWidth;
            float firstX = resetRight + ButtonGap;
            float rightLimit = acceptLeft - ButtonGap;
            float buttonWidth = (rightLimit - firstX - ButtonGap) / 2f;

            if (buttonWidth < MinimumButtonWidth)
            {
                return false;
            }

            float secondX = firstX + buttonWidth + ButtonGap;
            DrawButtons(rect, firstX, secondX, buttonWidth, select);
            return true;
        }

        internal static void SelectMaximum(
            List<TransferableOneWay> transferables,
            bool selectPawns)
        {
            if (transferables == null)
            {
                return;
            }

            for (int i = 0; i < transferables.Count; i++)
            {
                TransferableOneWay transferable = transferables[i];
                if (transferable == null ||
                    !transferable.HasAnyThing ||
                    transferable.ThingDef == null)
                {
                    continue;
                }

                bool isPawn = transferable.ThingDef.category == ThingCategory.Pawn;
                if (isPawn != selectPawns)
                {
                    continue;
                }

                transferable.AdjustTo(transferable.GetMaximumToTransfer());
            }

            SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
        }

        internal static bool IsModLoaded(string packageId)
        {
            if (string.IsNullOrEmpty(packageId))
            {
                return false;
            }

            List<ModContentPack> runningMods = LoadedModManager.RunningModsListForReading;
            if (runningMods == null)
            {
                return false;
            }

            for (int i = 0; i < runningMods.Count; i++)
            {
                ModContentPack mod = runningMods[i];
                if (mod != null && mod.PackageId == packageId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
