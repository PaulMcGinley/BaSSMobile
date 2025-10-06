using UnityEngine;

public class SensorTest : MonoBehaviour
{
    private string _sensorInfo = "";

    private void Start()
    {
        Debug.Log("Starting sensor test...");

        // Enable sensors
        Input.gyro.enabled = true;
        Input.compass.enabled = true;
        if (SystemInfo.supportsLocationService)
            Input.location.Start();
    }

    private void Update()
    {
        // Build a display string
        _sensorInfo = "";

        // Accelerometer
        if (SystemInfo.supportsAccelerometer)
        {
            Vector3 accel = Input.acceleration;
            _sensorInfo += $"Acc: {accel.x:F2}, {accel.y:F2}, {accel.z:F2}\n";
        }

        // Gyroscope
        if (SystemInfo.supportsGyroscope)
        {
            Vector3 rot = Input.gyro.rotationRate;
            _sensorInfo += $"Gyro: {rot.x:F2}, {rot.y:F2}, {rot.z:F2}\n";
        }

        // Compass
        if (Input.compass.enabled)
        {
            _sensorInfo += $"Compass: {Input.compass.trueHeading:F1}°\n";
        }

        // GPS
        if (!SystemInfo.supportsLocationService ||
            Input.location.status != LocationServiceStatus.Running) return;
        
        var loc = Input.location.lastData;
        _sensorInfo += $"GPS: {loc.latitude:F5}, {loc.longitude:F5}\n";
        //_sensorInfo += $"Alt: {loc.altitude:F1}m";
        _sensorInfo += $"Alt: {loc.altitude:F1}m Speed: {loc.horizontalAccuracy:F2}m\n"; // Speed not working properly on iOS
    }

    private void OnGUI()
    {
        var style = new GUIStyle
        {
            fontSize = 80,
            padding = new RectOffset(10, 0, 0, 0),
            normal =
            {
                textColor = Color.white
            },
            alignment = TextAnchor.MiddleLeft
        };

        var rect = new Rect(20, 0, Screen.width, Screen.height);
        GUI.Label(rect, _sensorInfo, style);
    }
}
