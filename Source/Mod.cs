using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.UniversalTransportPacking
{
    public sealed class UniversalTransportPackingMod : Mod
    {
        public UniversalTransportPackingMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony("lilly.universaltransportpacking");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
