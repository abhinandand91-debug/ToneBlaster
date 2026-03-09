using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicInputReader : MonoBehaviour
{
    [SerializeField] private int sampleRate = 44100;
    [SerializeField] private int clipLengthSeconds = 1;
    [SerializeField] private int sampleWindowSize = 2048;

    private AudioClip microphoneClip;
    private string microphoneDevice;
    private float[] sampleBuffer;

    public bool IsReady
    {
        get
        {
            return microphoneClip != null;
        }
    }

    public int SampleRate
    {
        get
        {
            return sampleRate;
        }
    }

    public int SampleWindowSize
    {
        get
        {
            return sampleWindowSize;
        }
    }

    private void Awake()
    {
        sampleBuffer = new float[sampleWindowSize];
    }

    private void Start()
    {
        StartMicrophone();
    }

    private void OnDisable()
    {
        StopMicrophone();
    }

    public bool TryGetLatestSamples(out float[] samples)
    {
        samples = null;
        
        int micPosition = Microphone.GetPosition(microphoneDevice);

        if (micPosition < sampleWindowSize)
        {
            return false;
        }

        int startPosition = micPosition - sampleWindowSize;

        bool success = microphoneClip.GetData(sampleBuffer, startPosition);

        if (success == false)
        {
            return false;
        }

        samples = sampleBuffer;
        return true;
    }

    private void StartMicrophone()
    {
        microphoneDevice = Microphone.devices[0];

        microphoneClip = Microphone.Start(microphoneDevice, true, clipLengthSeconds, sampleRate);

        Debug.Log("Mic started: " + microphoneDevice);
    }

    private void StopMicrophone()
    {

        if (Microphone.IsRecording(microphoneDevice))
        {
            Microphone.End(microphoneDevice);
        }
    }
}