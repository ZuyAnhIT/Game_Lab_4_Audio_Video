using UnityEngine;

public class Lab1_SoundControl : MonoBehaviour
{
    private AudioSource myAudioSource;

    void Start()
    {
        // Lấy component AudioSource đang gắn trên cùng GameObject này
        myAudioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Nhấn Space để phát
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Play(): Phát clip. Nếu đang phát mà bấm tiếp sẽ phát lại từ đầu hoặc đè lên tùy settings
            // PlayOneShot(clip): Thường dùng cho SFX bắn súng (nhiều tiếng chồng lên nhau)
            myAudioSource.Play();
            Debug.Log("Playing Sound...");
        }

        // Nhấn S để dừng
        if (Input.GetKeyDown(KeyCode.S))
        {
            myAudioSource.Stop();
            Debug.Log("Stopped Sound.");
        }
    }
}