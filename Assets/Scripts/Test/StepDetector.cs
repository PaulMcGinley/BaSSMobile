using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class StepDetector : MonoBehaviour
{
    // Configuration parameters
    public float stepThreshold = 1.2f;                              // Acceleration magnitude to detect a step
    public float stepCooldown = 0.3f;                               // Minimum time between steps (s)

    private int _stepCount = 0;                                     // Total steps detected
    private float _lastStepTime = 0f;                               // Time of last detected step
    private float _idleTime = 1f;                                   // Time after last step before activity is idle
    
    private readonly Queue<float> _stepTimes = new();               // Queue to hold recent step intervals for averaging
    public int sampleSize = 5;                                      // Number of steps for averaging

    private string _activity = "Idle";                              // Current activity classification

    private void Update()
    {
        // Clear step times if idle for more than _idleTime
        if ((_stepTimes.Count > 0) && ((Time.time - _lastStepTime) > _idleTime))
            _stepTimes.Clear();
        
        var accel = Input.acceleration;                             // Get accelerometer data
        var magnitude = accel.magnitude;                            // Calculate magnitude

        // Detect step based on threshold and cooldown
        if ((magnitude > stepThreshold) && ((Time.time - _lastStepTime) > stepCooldown))
        {
            _stepCount++;
            float stepInterval = Time.time - _lastStepTime;         // Time since last step
            _lastStepTime = Time.time;                              // Update last step time

            _stepTimes.Enqueue(stepInterval);                       // Add interval to queue
            
            // Maintain queue size
            if (_stepTimes.Count > sampleSize)
                _stepTimes.Dequeue();                               // Remove oldest interval if exceeding sample size
        }

        ClassifyMovement();                                         // Update activity classification
    }

    private void ClassifyMovement()
    {
        // If no steps detected recently, classify as idle
        if (_stepTimes.Count == 0)
        {
            _activity = "Idle";
            return;
        }

        // Calculate average step interval
        float avgInterval = _stepTimes.Sum();   // Sum of intervals
        avgInterval /= _stepTimes.Count;        // Average interval

        float stepsPerSecond = 1f / avgInterval;

        // Classify activity based on steps per second
        _activity = stepsPerSecond switch
        {
            < 1.5f => "Walking",
            < 3.5f => "Running",
            < 10f => "Cycling", // Slow             // TODO: Get actual average speed
            < 20f => "Cycling", // Average          // TODO: Get actual average speed
            < 40f => "Cycling", // Fast             // TODO: Get actual average speed
            _ => "Driving"
        };
    }

    private void OnGUI()
    {
        var style = new GUIStyle
        {
            fontSize = 80,
            padding = new RectOffset(50, 0, 200, 0),
            normal =
            {
                textColor = Color.white
            },
            alignment = TextAnchor.UpperLeft
        };
        
        // Display step count and activity
        GUI.Label(new Rect(20, 20, 600, 200), $"Steps: {_stepCount}\n{_activity}", style);
    }
}
