using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionDamageSystem : MonoBehaviour
{
    [SerializeField] private DamageProfile damageProfile;
    [SerializeField] private TankDamageReceiver[] tankDamageReceivers;

    private void OnEnable()
    {
        ProjectileImpactEvents.ImpactOccurred += HandleImpactOccurred;
    }

    private void OnDisable()
    {
        ProjectileImpactEvents.ImpactOccurred -= HandleImpactOccurred;
    }

    private void HandleImpactOccurred(ImpactData impactData)
    {
        if (damageProfile == null || tankDamageReceivers == null)
        {
            return;
        }

        for (int i = 0; i < tankDamageReceivers.Length; i++)
        {
            TankDamageReceiver receiver = tankDamageReceivers[i];

            if (receiver == null)
            {
                continue;
            }

            if (receiver.TankController == null)
            {
                continue;
            }

            if (receiver.TankController == impactData.SourceTank)
            {
                continue;
            }

            Vector2 tankPosition = receiver.TankController.transform.position;
            float distance = Vector2.Distance(tankPosition, impactData.Position);

            if (distance > damageProfile.impactRadius)
            {
                continue;
            }

            float t = 1f - (distance / damageProfile.impactRadius);
            float damage = Mathf.Lerp(damageProfile.minDamage, damageProfile.maxDamage, t);

            receiver.ApplyDamage(damage);

            Debug.Log(receiver.name + " took damage: " + damage.ToString("F1"));
        }
    }
}
