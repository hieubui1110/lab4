using UnityEngine;

public class GlobalAudioController : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;

            AudioListener.volume = isMuted ? 0f : 1f;

            if (!isMuted && isPaused)
            {
                AudioListener.pause = false;
                isPaused = false;
            }

            Debug.Log(isMuted ? "Audio Muted" : "Audio Unmuted");
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isMuted) return;

            isPaused = !isPaused;
            AudioListener.pause = isPaused;

            Debug.Log(isPaused ? "Audio Paused" : "Audio Resumed");
        }
    }
}
