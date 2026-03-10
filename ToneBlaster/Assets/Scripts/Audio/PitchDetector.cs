using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PitchDetector : MonoBehaviour
{
    [SerializeField] private MicInputReader micInputReader;
    [SerializeField] private float minAmplitude = 0.01f;
    [SerializeField] private float minFrequency = 80f;
    [SerializeField] private float maxFrequency = 400f;
    [SerializeField] private float smoothingSpeed = 10f;

    private float currentFrequency;
    private float smoothedFrequency;

    public float CurrentFrequency
    {
        get
        {
            return smoothedFrequency;
        }
    }

    private void Update()
    {
        if (micInputReader.TryGetLatestSamples(out float[] samples) == false)
        {
            return;
        }

        float detectedFrequency = DetectFrequency(samples, micInputReader.SampleRate);

        if (detectedFrequency <= 0f)
        {
            smoothedFrequency = 0f;
            return;
        }

        if (smoothedFrequency <= 0f)
        {
            smoothedFrequency = detectedFrequency;
        }
        else
        {
            smoothedFrequency = Mathf.Lerp(
                smoothedFrequency,
                detectedFrequency,
                Time.deltaTime * smoothingSpeed
            );
        }

        currentFrequency = detectedFrequency;
    }

    private float DetectFrequency(float[] samples, int sampleRate)
    {
        float amplitude = CalculateAverageAmplitude(samples);

        if (amplitude < minAmplitude)
        {
            return 0f;
        }

        int minLag = Mathf.FloorToInt(sampleRate / maxFrequency);
        int maxLag = Mathf.CeilToInt(sampleRate / minFrequency);

        if (maxLag >= samples.Length)
        {
            maxLag = samples.Length - 1;
        }

        float bestCorrelation = 0f;
        int bestLag = -1;

        for (int lag = minLag; lag <= maxLag; lag++)
        {
            float correlation = 0f;

            for (int i = 0; i < samples.Length - lag; i++)
            {
                correlation += samples[i] * samples[i + lag];
            }

            if (correlation > bestCorrelation)
            {
                bestCorrelation = correlation;
                bestLag = lag;
            }
        }

        if (bestLag <= 0)
        {
            return 0f;
        }

        return (float)sampleRate / bestLag;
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