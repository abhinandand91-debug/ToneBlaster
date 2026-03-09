using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NoteMarkerSpawner : MonoBehaviour
{
    [SerializeField] private NoteMapConfig noteMapConfig;
    [SerializeField] private GameObject noteMarkerPrefab;
    [SerializeField] private float groundY = -4.4f;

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
            

            Vector3 position = new Vector3(note.landingX, groundY, 0f);

            GameObject marker = Instantiate(noteMarkerPrefab, position, Quaternion.identity, transform);

            TextMeshPro text = marker.GetComponent<TextMeshPro>();

            if (text != null)
            {
                text.text = note.noteName;
            }
        }
    }
}