using UnityEngine;

public class AudioController : MonoBehaviour
{
    public AudioSource src;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            src.Play();
            Debug.Log("Lab 1: Dang phat am thanh SFX");
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            src.Stop();
            Debug.Log("Lab 1: Da dung am thanh SFX");
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;
            Debug.Log("Lab 3: Toggle Mute - Volume hien tai: " + AudioListener.volume);
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            AudioListener.pause = !AudioListener.pause;
            Debug.Log("Lab 3: Toggle Pause - Trang thai Pause: " + AudioListener.pause);
        }
    }
}
