using System.Runtime.CompilerServices;
using NoInstaKills.CustomData;

namespace NoInstaKills.CustomFunctions;

public static class CFDressGirlAI
{
    private static readonly ConditionalWeakTable<DressGirlAI, CDDressGirlAI> table = new();

    public static CDDressGirlAI GetTableCDDressGirlAI(this DressGirlAI dressGirl)
    {
        return table.GetOrCreateValue(dressGirl);
    }
}
