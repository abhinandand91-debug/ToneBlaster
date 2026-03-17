using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "TankConfig", menuName = "ToneBlaster/Tank/Tank Config")]
public class TankConfig : ScriptableObject
{
    public float moveSpeed = 5f;
    public float aimSpeed = 90f;
    public float minAngle = -10f;
    public float maxAngle = 80f;

    public float shootDirection = 1f;
}