using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class VoicePitchDebugUI : MonoBehaviour
{
    [SerializeField] private VoiceNoteMapper voiceNoteMapper;
    [SerializeField] private TextMeshProUGUI debugText;

    private void Update()
    {
        debugText.text = "Freq: " + voiceNoteMapper.CurrentFrequency.ToString("F1") + "\nNote: " + voiceNoteMapper.CurrentNoteName;
    }
}