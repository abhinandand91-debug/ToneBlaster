using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NoteMapConfig", menuName = "ToneBlaster/Notes/Note Map Config")]
public class NoteMapConfig : ScriptableObject
{
    public List<NoteMapping> notes = new List<NoteMapping>();

    public NoteMapping GetNoteAtIndex(int index)
    {
        if (index < 0 || index >= notes.Count)
        {
            return null;
        }

        return notes[index];
    }
    
    public int NoteCount
    {
        get
        {
            if (notes == null)
            {
                return 0;
            }

            return notes.Count;
        }
    }
}
