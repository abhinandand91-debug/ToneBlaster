using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NoteHoldConfig", menuName = "ToneBlaster/Notes/Note Hold Config")]
public class NoteHoldConfig : ScriptableObject
{
    public float requiredHoldTime = 1.5f;
}
