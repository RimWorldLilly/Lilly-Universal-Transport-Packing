using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.UniversalTransportPacking
{
    public sealed class UniversalTransportPackingMod : Mod
    {
        private static string pawnCountBuffer = "10";
        public static UniversalTransportPackingMod Instance { get; private set; }
        public UniversalTransportPackingSettings Settings { get; private set; }

        public UniversalTransportPackingMod(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<UniversalTransportPackingSettings>();
            new Harmony("lilly.universaltransportpacking").PatchAll(Assembly.GetExecutingAssembly());
        }

        public override string SettingsCategory() => "Lilly Universal Transport Packing";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("LillyUniversalTransportPacking_SettingsPawnCount".Translate(Settings.pawnCount));
            listing.IntEntry(ref Settings.pawnCount, ref pawnCountBuffer, 1, 1);
            Settings.pawnCount = Mathf.Clamp(Settings.pawnCount, 1, 500);
            listing.GapLine();
            listing.Label("LillyUniversalTransportPacking_SettingsReserveMass".Translate(Settings.reserveMass.ToString("0.##")));
            Settings.reserveMass = listing.Slider(Settings.reserveMass, 0f, 10000f);
            listing.GapLine();
            listing.Label("LillyUniversalTransportPacking_SettingsPawnSort".Translate());
            if (listing.ButtonText(("LillyUniversalTransportPacking_PawnSort_" + Settings.pawnSortMode).Translate()))
                Settings.pawnSortMode = (Settings.pawnSortMode + 1) % 4;
            listing.Label("LillyUniversalTransportPacking_SettingsItemSort".Translate());
            if (listing.ButtonText(("LillyUniversalTransportPacking_ItemSort_" + Settings.itemSortMode).Translate()))
                Settings.itemSortMode = (Settings.itemSortMode + 1) % 4;
            listing.End();
            Settings.Write();
        }
    }
}