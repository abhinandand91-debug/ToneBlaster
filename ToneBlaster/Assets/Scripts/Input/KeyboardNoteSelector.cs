using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardNoteSelector : MonoBehaviour
{
    [SerializeField] private NoteMapConfig noteMapConfig;

    private NoteMapping currentNote;

    public bool HasSelectedNote
    {
        get
        {
            return currentNote != null;
        }
    }

    public NoteMapping CurrentNote
    {
        get
        {
            return currentNote;
        }
    }

    private void Update()
    {
        TrySelectNote(KeyCode.Alpha1, 0);
        TrySelectNote(KeyCode.Alpha2, 1);
        TrySelectNote(KeyCode.Alpha3, 2);
        TrySelectNote(KeyCode.Alpha4, 3);
        TrySelectNote(KeyCode.Alpha5, 4);
        TrySelectNote(KeyCode.Alpha6, 5);
        TrySelectNote(KeyCode.Alpha7, 6);
        TrySelectNote(KeyCode.Alpha8, 7);
        TrySelectNote(KeyCode.Alpha9, 8);
        TrySelectNote(KeyCode.Alpha0, 9);
        TrySelectNote(KeyCode.Minus, 10);
        TrySelectNote(KeyCode.Equals, 11);
    }

    private void TrySelectNote(KeyCode keyCode, int noteIndex)
    {
        if (Input.GetKeyDown(keyCode) == false)
        {
            return;
        }

        if (noteMapConfig == null)
        {
            return;
        }

        NoteMapping selectedNote = noteMapConfig.GetNoteAtIndex(noteIndex);

        if (selectedNote == null)
        {
            return;
        }

        currentNote = selectedNote;

        Debug.Log("Selected Note: " + selectedNote.noteName);
    }
}