using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PitchDetector : MonoBehaviour
{
    [SerializeField] private MicInputReader micInputReader;
    [SerializeField] private float minAmplitude = 0.01f;

    private float currentFrequency;

    public float CurrentFrequency
    {
        get
        {
            return currentFrequency;
        }
    }

    private void Update()
    {
        currentFrequency = DetectFrequency(samples, micInputReader.SampleRate);
    }

    private float DetectFrequency(float[] samples, int sampleRate)
    {
        float amplitude = CalculateAverageAmplitude(samples);

        if (amplitude < minAmplitude)
        {
            return 0f;
        }

        int zeroCrossings = 0;

        for (int i = 1; i < samples.Length; i++)
        {
            bool crossedUp = samples[i - 1] <= 0f && samples[i] > 0f;
            bool crossedDown = samples[i - 1] >= 0f && samples[i] < 0f;

            if (crossedUp || crossedDown)
            {
                zeroCrossings++;
            }
        }

        float duration = (float)samples.Length / sampleRate;

        if (duration <= 0f)
        {
            return 0f;
        }

        float cycles = zeroCrossings * 0.5f;
        return cycles / duration;
    }

    private float CalculateAverageAmplitude(float[] samples)
    {
        float sum = 0f;

        for (int i = 0; i < samples.Length; i++)
        {
            sum += Mathf.Abs(samples[i]);
        }

        return sum / samples.Length;
    }
}