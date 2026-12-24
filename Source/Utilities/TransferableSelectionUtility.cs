using System;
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
        private const float ButtonHeight = 32f;
        private const float ButtonYFromBottom = 84f;
        private const float MinimumButtonWidth = 74f;
        private const float ButtonGap = 5f;

        internal static List<TransferableOneWay> GetTransferables(object dialog, FieldInfo field, string name)
        {
            if (dialog == null || field == null)
            {
                Log.ErrorOnce("[Lilly Universal Transport Packing] Missing transferables field: " + name, 74311001);
                return null;
            }
            var result = field.GetValue(dialog) as List<TransferableOneWay>;
            if (result == null) Log.ErrorOnce("[Lilly Universal Transport Packing] Transferables unavailable: " + name, 74311002);
            return result;
        }

        internal static void DrawButtons(Rect rect, float firstX, float secondX, float buttonWidth, Action<int> action)
        {
            if (action == null || buttonWidth < MinimumButtonWidth) return;
            float y = rect.height - ButtonYFromBottom;
            float half = (ButtonHeight - 3f) / 2f;
            DrawButton(new Rect(firstX, y, buttonWidth, half), "LillyUniversalTransportPacking_SelectAllPawns", () => action(0));
            DrawButton(new Rect(secondX, y, buttonWidth, half), "LillyUniversalTransportPacking_SelectAllItems", () => action(1));
            DrawButton(new Rect(firstX, y + half + 3f, buttonWidth, half), "LillyUniversalTransportPacking_SelectPawnCount", () => action(2));
            DrawButton(new Rect(secondX, y + half + 3f, buttonWidth, half), "LillyUniversalTransportPacking_FillItems", () => action(3));
        }

        private static void DrawButton(Rect rect, string key, Action action)
        {
            if (Widgets.ButtonText(rect, key.Translate(), true, true, true, null))
            {
                SoundDefOf.Tick_High.PlayOneShotOnCamera(null);
                action();
            }
        }

        internal static bool DrawBetweenResetAndAccept(Rect rect, Action<int> action)
        {
            const float vanillaWidth = 160f;
            float firstX = rect.width / 2f + vanillaWidth / 2f + ButtonGap;
            float right = rect.width - vanillaWidth - ButtonGap - 76f;
            float width = (right - firstX - ButtonGap) / 2f;
            if (width < MinimumButtonWidth) return false;
            DrawButtons(rect, firstX, firstX + width + ButtonGap, width, action);
            DrawSettingsButton(rect);
            return true;
        }

        internal static void DrawSortButton(Rect rect, List<TransferableOneWay> transferables)
        {
            if (transferables == null) return;
            Rect button = new Rect(rect.width - 174f, 39f, 164f, 28f);
            if (Widgets.ButtonText(button, "LillyUniversalTransportPacking_Sort".Translate()))
            {
                List<FloatMenuOption> options = new List<FloatMenuOption>();
                for (int i = 0; i < 4; i++)
                {
                    int mode = i;
                    options.Add(new FloatMenuOption(("LillyUniversalTransportPacking_PawnSort_" + i).Translate(),
                        () => { UniversalTransportPackingMod.Instance.Settings.pawnSortMode = mode; Sort(transferables); }));
                }
                for (int i = 0; i < 4; i++)
                {
                    int mode = i;
                    options.Add(new FloatMenuOption(("LillyUniversalTransportPacking_ItemSort_" + i).Translate(),
                        () => { UniversalTransportPackingMod.Instance.Settings.itemSortMode = mode; Sort(transferables); }));
                }
                Find.WindowStack.Add(new FloatMenu(options));
            }
        }

        internal static void Sort(List<TransferableOneWay> list)
        {
            if (list == null || UniversalTransportPackingMod.Instance == null) return;
            var settings = UniversalTransportPackingMod.Instance.Settings;
            list.Sort((a, b) =>
            {
                bool ap = a?.ThingDef?.category == ThingCategory.Pawn;
                bool bp = b?.ThingDef?.category == ThingCategory.Pawn;
                if (ap != bp) return ap ? -1 : 1;
                if (ap)
                {
                    Pawn pa = a.AnyThing as Pawn;
                    Pawn pb = b.AnyThing as Pawn;
                    int result = settings.pawnSortMode switch
                    {
                        1 => string.Compare(pa?.LabelShort, pb?.LabelShort, StringComparison.CurrentCultureIgnoreCase),
                        2 => (pb?.health?.summaryHealth?.SummaryHealthPercent ?? 0f).CompareTo(pa?.health?.summaryHealth?.SummaryHealthPercent ?? 0f),
                        3 => (pb?.GetStatValue(StatDefOf.MoveSpeed) ?? 0f).CompareTo(pa?.GetStatValue(StatDefOf.MoveSpeed) ?? 0f),
                        _ => (pb?.kindDef?.combatPower ?? 0f).CompareTo(pa?.kindDef?.combatPower ?? 0f)
                    };
                    return result != 0 ? result : string.Compare(pa?.LabelShort, pb?.LabelShort, StringComparison.CurrentCultureIgnoreCase);
                }
                int itemResult = settings.itemSortMode switch
                {
                    1 => a.ThingDef.GetStatValueAbstract(StatDefOf.Mass).CompareTo(b.ThingDef.GetStatValueAbstract(StatDefOf.Mass)),
                    2 => b.ThingDef.GetStatValueAbstract(StatDefOf.Mass).CompareTo(a.ThingDef.GetStatValueAbstract(StatDefOf.Mass)),
                    3 => b.ThingDef.BaseMarketValue.CompareTo(a.ThingDef.BaseMarketValue),
                    _ => string.Compare(a.ThingDef.label, b.ThingDef.label, StringComparison.CurrentCultureIgnoreCase)
                };
                return itemResult;
            });
        }

        internal static void SelectMaximum(List<TransferableOneWay> list, bool pawns)
        {
            if (list == null) return;
            foreach (TransferableOneWay item in list)
            {
                if (item?.ThingDef == null || (item.ThingDef.category == ThingCategory.Pawn) != pawns) continue;
                item.AdjustTo(item.GetMaximumToTransfer());
            }
        }

        internal static void SelectPawnCount(List<TransferableOneWay> list)
        {
            if (list == null) return;
            Sort(list);
            int remaining = UniversalTransportPackingMod.Instance.Settings.pawnCount;
            foreach (TransferableOneWay item in list)
            {
                if (item?.ThingDef?.category != ThingCategory.Pawn) continue;
                int take = Math.Min(remaining, item.GetMaximumToTransfer());
                item.AdjustTo(take);
                remaining -= take;
            }
        }

        internal static void FillItems(List<TransferableOneWay> list, float capacity, Func<float> massUsage)
        {
            if (list == null || massUsage == null || capacity <= 0f) return;
            float reserve = UniversalTransportPackingMod.Instance.Settings.reserveMass;
            Sort(list);
            foreach (TransferableOneWay item in list)
            {
                if (item?.ThingDef == null || item.ThingDef.category == ThingCategory.Pawn) continue;
                int low = item.CountToTransfer;
                int high = item.GetMaximumToTransfer();
                int best = low;
                while (low <= high)
                {
                    int mid = low + (high - low) / 2;
                    item.AdjustTo(mid);
                    if (massUsage() <= capacity - reserve)
                    {
                        best = mid;
                        low = mid + 1;
                    }
                    else high = mid - 1;
                }
                item.AdjustTo(best);
            }
        }

        internal static void IsModLoadedDummy() { }

        internal static void DrawSettingsButton(Rect rect)\n        {\n            Rect button = new Rect(rect.width - 160f - 70f - 6f, rect.height - 55f - 17f, 70f, 40f);\n            if (Widgets.ButtonText(button, "LillyUniversalTransportPacking_Settings".Translate()))\n                Find.WindowStack.Add(new Dialog_ModSettings(UniversalTransportPackingMod.Instance));\n        }\n\n        internal static void DrawSettingsButton(Rect rect)
        {
            Rect button = new Rect(rect.width - 160f - 70f - 6f, rect.height - 55f - 17f, 70f, 40f);
            if (Widgets.ButtonText(button, "LillyUniversalTransportPacking_Settings".Translate()))
                Find.WindowStack.Add(new Dialog_ModSettings(UniversalTransportPackingMod.Instance));
        }

        internal static bool IsModLoaded(string packageId)
        {
            foreach (ModContentPack mod in LoadedModManager.RunningModsListForReading)
                if (mod != null && mod.PackageId == packageId) return true;
            return false;
        }
    }
}