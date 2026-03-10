using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NoteMapConfig", menuName = "ToneBlaster/Notes/Note Map Config")]
public class NoteMapConfig : ScriptableObject
{
    public List<NoteMapping> notes = new List<NoteMapping>();

    public NoteMapping GetNoteAtIndex(int index)
    {
        return notes[index];
    }
    
    public int NoteCount
    {
        get
        {
            return notes.Count;
        }
    }
    
    public NoteMapping GetNoteByName(string noteName)
    {
        for (int i = 0; i < notes.Count; i++)
        {
            if (notes[i].noteName == noteName)
            {
                return notes[i];
            }
        }
        return null;
    }
}
