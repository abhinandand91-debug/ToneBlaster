using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NoteMarkerSpawner : MonoBehaviour
{
    [SerializeField] private NoteMapConfig noteMapConfig;
    [SerializeField] private GameObject noteMarkerPrefab;

    [SerializeField] private float startX = -8f;
    [SerializeField] private float spacing = 1.45f;
    [SerializeField] private float groundY = -3.35f;

    private void Start()
    {
        SpawnMarkers();
    }

    private void SpawnMarkers()
    {
        
        for (int i = 0; i < noteMapConfig.NoteCount; i++)
        {
            NoteMapping note = noteMapConfig.GetNoteAtIndex(i);

            if (note == null)
            {
                continue;
            }

            Vector3 position = new Vector3(startX + i * spacing, groundY, 0f);

            GameObject marker = Instantiate(noteMarkerPrefab, position, Quaternion.identity, transform);

            TextMeshPro markerText = marker.GetComponent<TextMeshPro>();

            if (markerText != null)
            {
                markerText.text = note.noteName;
            }
        }
    }
}