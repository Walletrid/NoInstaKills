using System.Runtime.CompilerServices;
using NoInstaKills.CustomData;

namespace NoInstaKills.CustomFunctions;

public static class CFSandWormAI
{
    private static readonly ConditionalWeakTable<SandWormAI, CDSandWormAI> table = new();

    public static CDSandWormAI GetTableCdSandWormAI(this SandWormAI worm)
    {
        return table.GetOrCreateValue(worm);
    }
}
