using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LivePitchDetector : MonoBehaviour
{
    private AudioPitchEstimator pitchEstimator;
    private AudioSource audioSource;
    
    public GameObject _circle;
    public float startY;

    public float minFrequency = 40f;
    public float maxFrequency = 1000f;
    public float minY = 0f;
    public float maxY = 200f;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        pitchEstimator = gameObject.AddComponent<AudioPitchEstimator>();
        startY = _circle.transform.position.y;
    }

    void Update()
    {
        var value = pitchEstimator.Estimate(audioSource);

        if (!float.IsNaN(value))
        {
            float frequency = value;
            string note = FrequencyToNote(frequency);
            float targetY = frequency + 500f;
            float smoothSpeed = 5f;
            float newY = Mathf.Lerp(_circle.transform.position.y, targetY, Time.deltaTime * smoothSpeed);
            
            Debug.Log($"Pitch: {frequency:F1} Hz  | Note: {note}");
            
            _circle.transform.position = new Vector3(_circle.transform.position.x, newY, _circle.transform.position.z);
        }
        else
        {
            _circle.transform.position = new Vector3(_circle.transform.position.x, startY, _circle.transform.position.z);
            Debug.Log("Pitch: N/A");       
        }
        
    }

    private string FrequencyToNote(float frequency)
    {
        double a4 = 440.0;
        double semitonesFromA4 = 12 * Mathf.Log((float)(frequency / a4), 2f);
        int nearestNote = Mathf.RoundToInt((float)semitonesFromA4) + 57;

        string[] noteNames = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };
        int octave = (nearestNote / 12) - 1;
        string noteName = noteNames[nearestNote % 12];

        return noteName + octave;
    }
}