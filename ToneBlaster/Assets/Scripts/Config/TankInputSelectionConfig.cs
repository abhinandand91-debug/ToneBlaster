using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TankInputSelectionConfig", menuName = "ToneBlaster/Input/Input Selection Config")]
public class TankInputSelectionConfig : ScriptableObject
{
   public TankInputMode InputMode = TankInputMode.Keyboard;
   
}