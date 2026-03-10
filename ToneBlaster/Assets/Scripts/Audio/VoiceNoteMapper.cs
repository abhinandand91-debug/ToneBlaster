using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoiceNoteMapper : MonoBehaviour
{
    [SerializeField] private PitchDetector pitchDetector;
    [SerializeField] private NoteMapConfig noteMapConfig;

    private string currentNoteName = "-";

    public string CurrentNoteName
    {
        get
        {
            return currentNoteName;
        }
    }

    public float CurrentFrequency
    {
        get
        {
            return pitchDetector.CurrentFrequency;
        }
    }

    public bool HasValidNote
    {
        get
        {
            return CurrentFrequency > 0f && CurrentNoteName != "-";
        }
    }
    
    private void Update()
    {
        currentNoteName = GetNearestAllowedNoteName(CurrentFrequency);
    }

    private string GetNearestAllowedNoteName(float frequency)
    {
        float bestDifference = float.MaxValue;
        string bestNoteName = "-";

        for (int i = 0; i < noteMapConfig.NoteCount; i++)
        {
            NoteMapping note = noteMapConfig.GetNoteAtIndex(i);
            
            float targetFrequency = GetFrequencyFromNoteName(note.noteName);
            
            float difference = Mathf.Abs(frequency - targetFrequency);

            if (difference < bestDifference)
            {
                bestDifference = difference;
                bestNoteName = note.noteName;
            }
        }

        return bestNoteName;
    }

    private float GetFrequencyFromNoteName(string noteName)
    {
        switch (noteName)
        {
            case "B2":
                return 123.47f;
            case "C3":
                return 130.81f;
            case "C#3":
                return 138.59f;
            case "D3":
                return 146.83f;
            case "D#3":
                return 155.56f;
            case "E3":
                return 164.81f;
            case "F3":
                return 174.61f;
            case "F#3":
                return 185.00f;
            case "G3":
                return 196.00f;
            case "G#3":
                return 207.65f;
            case "A3":
                return 220.00f;
            case "A#3":
                return 233.08f;
        }

        return 0f;
    }
}