using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class NoteDebugUI : MonoBehaviour
{
    [SerializeField] private KeyboardNoteSelector keyboardNoteSelector;
    [SerializeField] private NoteHoldConfig noteHoldConfig;
    [SerializeField] private TextMeshProUGUI debugText;

    private void Update()
    {
        if (debugText == null)
        {
            return;
        }

        if (keyboardNoteSelector == null)
        {
            debugText.text = "Note: -\nHold: 0.00";
            return;
        }

        if (keyboardNoteSelector.HasSelectedNote == false)
        {
            debugText.text = "Note: -\nHold: 0.00";
            return;
        }

        NoteMapping note = keyboardNoteSelector.CurrentNote;
        float holdTime = keyboardNoteSelector.CurrentHoldTime;
        float requiredHoldTime = 0f;

        if (noteHoldConfig != null)
        {
            requiredHoldTime = noteHoldConfig.requiredHoldTime;
        }

        debugText.text = "Note: " + note.noteName + "\nHold: " + holdTime.ToString("F2") + " / " + requiredHoldTime.ToString("F2");
    }
}