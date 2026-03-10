using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class VoiceNoteSelector : MonoBehaviour
{
    [SerializeField] private VoiceNoteMapper voiceNoteMapper;
    [SerializeField] private NoteMapConfig noteMapConfig;
    [SerializeField] private float noteConfirmTime = 0.15f;

    [SerializeField] private TurnManager turnManager;
    [SerializeField] private PlayerId playerId;

    public bool HasSelectedNote
    {
        get { return currentNote != null; }
    }

    public NoteMapping CurrentNote
    {
        get { return currentNote; }
    }

    public float CurrentHoldTime
    {
        get { return currentHoldTime; }
    }

    private NoteMapping currentNote;
    private float currentHoldTime;

    private string pendingNoteName;
    private float pendingNoteTime;

    private void Update()
    {
        if (IsTurnBlocked())
        {
            ResetState();
            return;
        }

        if (voiceNoteMapper == null || noteMapConfig == null)
        {
            ResetState();
            return;
        }

        if (voiceNoteMapper.HasValidNote == false)
        {
            ResetState();
            return;
        }

        string detectedNoteName = voiceNoteMapper.CurrentNoteName;

        if (string.IsNullOrEmpty(detectedNoteName) || detectedNoteName == "-")
        {
            ResetState();
            return;
        }

        if (pendingNoteName == detectedNoteName)
        {
            pendingNoteTime += Time.deltaTime;
        }
        else
        {
            pendingNoteName = detectedNoteName;
            pendingNoteTime = 0f;
        }

        if (pendingNoteTime < noteConfirmTime)
        {
            return;
        }

        NoteMapping detectedNote = noteMapConfig.GetNoteByName(detectedNoteName);

        if (detectedNote == null)
        {
            ResetState();
            return;
        }

        if (currentNote == detectedNote)
        {
            currentHoldTime += Time.deltaTime;
        }
        else
        {
            currentNote = detectedNote;
            currentHoldTime = 0f;

            Debug.Log(playerId + " Voice Note Selected: " + currentNote.noteName);
        }
    }

    public void ClearSelectedNote()
    {
        ResetState();
    }

    private bool IsTurnBlocked()
    {
        return turnManager.IsPlayersTurn(playerId) == false;
    }

    private void ResetState()
    {
        currentNote = null;
        currentHoldTime = 0f;
        pendingNoteName = null;
        pendingNoteTime = 0f;
    }
}