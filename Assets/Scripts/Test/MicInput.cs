using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MicInput : MonoBehaviour
{
    private AudioSource audioSource;
    private string micDevice;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (Microphone.devices.Length == 0)
        {
            Debug.LogWarning("No microphone found...");
            return;
        }

        micDevice = Microphone.devices[0];
        Debug.Log("Using mic: " + micDevice);

        audioSource.clip = Microphone.Start(micDevice, true, 1, 44100);
        audioSource.loop = true;

        while (!(Microphone.GetPosition(micDevice) > 0))
        {
        }

        audioSource.Play();
    }
}