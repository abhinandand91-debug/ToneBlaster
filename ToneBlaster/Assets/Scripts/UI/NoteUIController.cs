using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteUIController : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private NoteUIItem noteItemPrefab;

    private void OnEnable()
    {
        NoteEventSystem.NoteFired += HandleNoteFired;
    }

    private void OnDisable()
    {
        NoteEventSystem.NoteFired -= HandleNoteFired;
    }

    private void HandleNoteFired(string noteName, float duration)
    {
        SpawnNote(noteName, duration);
    }

    private void SpawnNote(string noteName, float duration)
    {
        NoteUIItem item = Instantiate(noteItemPrefab, container);
        item.Initialize(noteName, duration);
    }
}
