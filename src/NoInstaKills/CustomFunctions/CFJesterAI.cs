using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using GameNetcodeStuff;
using NoInstaKills.CustomData;
using UnityEngine;

namespace NoInstaKills.CustomFunctions;

public static class CFJesterAI
{
    private static readonly ConditionalWeakTable<JesterAI, CDJesterAI> table = new();

    public static CDJesterAI GetTableCDJesterAI(this JesterAI jester)
    {
        return table.GetOrCreateValue(jester);
    }
}
