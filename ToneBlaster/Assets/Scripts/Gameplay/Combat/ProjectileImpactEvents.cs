using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public static class ProjectileImpactEvents
{
    public static event Action<ImpactData> ImpactOccurred;

    public static void RaiseImpactOccurred(ImpactData impactData)
    {
        ImpactOccurred?.Invoke(impactData);
    }
}