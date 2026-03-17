using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankDamageReceiver : MonoBehaviour
{
    [SerializeField] private TankController tankController;
    [SerializeField] private Health health;

    public TankController TankController
    {
        get { return tankController; }
    }

    public Health Health
    {
        get { return health; }
    }

    public void ApplyDamage(float damage)
    {
        if (health == null)
        {
            return;
        }

        health.ApplyDamage(damage);
    }
}