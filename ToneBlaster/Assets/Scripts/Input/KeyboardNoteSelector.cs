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

    public float CurrentHoldTime
    {
        get
        {
            return currentHoldTime;
        }
    }

    private float currentHoldTime;

    private void Update()
    {
        NoteMapping heldNote = GetHeldNote();

        if (heldNote == null)
        {
            currentNote = null;
            currentHoldTime = 0f;
            return;
        }

        if (currentNote == heldNote)
        {
            currentHoldTime += Time.deltaTime;
        }
        else
        {
            currentNote = heldNote;
            currentHoldTime = 0f;

            Debug.Log("Selected Note: " + currentNote.noteName);
        }
    }

    private NoteMapping GetHeldNote()
    {
        if (noteMapConfig == null)
        {
            return null;
        }

        if (Input.GetKey(KeyCode.Alpha1))
        {
            return noteMapConfig.GetNoteAtIndex(0);
        }

        if (Input.GetKey(KeyCode.Alpha2))
        {
            return noteMapConfig.GetNoteAtIndex(1);
        }

        if (Input.GetKey(KeyCode.Alpha3))
        {
            return noteMapConfig.GetNoteAtIndex(2);
        }

        if (Input.GetKey(KeyCode.Alpha4))
        {
            return noteMapConfig.GetNoteAtIndex(3);
        }

        if (Input.GetKey(KeyCode.Alpha5))
        {
            return noteMapConfig.GetNoteAtIndex(4);
        }

        if (Input.GetKey(KeyCode.Alpha6))
        {
            return noteMapConfig.GetNoteAtIndex(5);
        }

        if (Input.GetKey(KeyCode.Alpha7))
        {
            return noteMapConfig.GetNoteAtIndex(6);
        }

        if (Input.GetKey(KeyCode.Alpha8))
        {
            return noteMapConfig.GetNoteAtIndex(7);
        }

        if (Input.GetKey(KeyCode.Alpha9))
        {
            return noteMapConfig.GetNoteAtIndex(8);
        }

        if (Input.GetKey(KeyCode.Alpha0))
        {
            return noteMapConfig.GetNoteAtIndex(9);
        }

        if (Input.GetKey(KeyCode.Minus))
        {
            return noteMapConfig.GetNoteAtIndex(10);
        }

        if (Input.GetKey(KeyCode.Equals))
        {
            return noteMapConfig.GetNoteAtIndex(11);
        }

        return null;
    }

    public void ClearSelectedNote()
    {
        currentNote = null;
        currentHoldTime = 0f;
    }
}