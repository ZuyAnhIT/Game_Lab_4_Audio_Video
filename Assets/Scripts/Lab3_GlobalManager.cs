using UnityEngine;

public class Lab3_GlobalManager : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
        // Phím M: Mute/Unmute
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;
            // Nếu mute thì volume = 0, ngược lại = 1
            AudioListener.volume = isMuted ? 0 : 1;
            Debug.Log("Muted: " + isMuted);
        }

        // Phím P: Pause/Resume
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused;
            AudioListener.pause = isPaused;
            Debug.Log("Global Pause: " + isPaused);
        }
    }
}