using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoiceNoteMapper : MonoBehaviour
{
    [SerializeField] private PitchDetector pitchDetector;

    public string CurrentNoteName
    {
        get
        {
            return GetNoteNameFromFrequency(pitchDetector != null ? pitchDetector.CurrentFrequency : 0f);
        }
    }

    public float CurrentFrequency
    {
        get
        {
            return pitchDetector.CurrentFrequency;
        }
    }

    public string GetNoteNameFromFrequency(float frequency)
    {
        float midi = 69f + 12f * Mathf.Log(frequency / 440f, 2f);
        int roundedMidi = Mathf.RoundToInt(midi);

        string[] noteNames = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };

        int noteIndex = roundedMidi % 12;
        int octave = (roundedMidi / 12) - 1;

        return noteNames[noteIndex] + octave;
    }
}