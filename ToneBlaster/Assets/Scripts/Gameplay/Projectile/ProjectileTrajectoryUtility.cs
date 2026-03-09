using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ProjectileTrajectoryUtility
{
    public static Vector2 CalculateLaunchVelocity(Vector2 startPosition, Vector2 targetPosition, float gravity, float flightTime)
    {
        float velocityX = (targetPosition.x - startPosition.x) / flightTime;
        
        float velocityY = (targetPosition.y - startPosition.y + 0.5f * gravity * flightTime * flightTime) / flightTime;

        return new Vector2(velocityX, velocityY);
    }

    public static float CalculateLaunchAngle(Vector2 velocity)
    {
        return Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
    }
}
