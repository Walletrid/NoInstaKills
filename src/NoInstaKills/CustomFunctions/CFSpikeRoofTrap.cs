using System.Runtime.CompilerServices;
using GameNetcodeStuff;
using NoInstaKills.CustomData;
using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public static class CFSpikeRoofTrap
{
    private static readonly ConditionalWeakTable<SpikeRoofTrap, CDSpikeRoofTrap> table = new();

    public static CDSpikeRoofTrap GetTableCDSpikeRoofTrap(this SpikeRoofTrap spiketrap)
    {
        return table.GetOrCreateValue(spiketrap);
    }
}
