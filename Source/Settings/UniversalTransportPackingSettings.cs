using Verse;

namespace Lilly.UniversalTransportPacking
{
    public class UniversalTransportPackingSettings : ModSettings
    {
        public int pawnCount = 10;
        public float reserveMass;
        public int pawnSortMode = 0;
        public int itemSortMode = 0;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref pawnCount, "pawnCount", 10);
            Scribe_Values.Look(ref reserveMass, "reserveMass", 0f);
            Scribe_Values.Look(ref pawnSortMode, "pawnSortMode", 0);
            Scribe_Values.Look(ref itemSortMode, "itemSortMode", 0);
            pawnCount = pawnCount < 1 ? 1 : pawnCount;
            reserveMass = reserveMass < 0f ? 0f : reserveMass;
            base.ExposeData();
        }
    }
}