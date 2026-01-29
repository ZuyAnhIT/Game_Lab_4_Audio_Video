using UnityEngine;
using UnityEngine.Video;

public class Lab5_Control : MonoBehaviour
{
    public VideoPlayer myVideo;   // Biến điều khiển hình ảnh
    public AudioSource myAudio;   // Biến điều khiển âm thanh (MỚI THÊM)

    void Update()
    {
        // Nhấn V để phát cả hai
        if (Input.GetKeyDown(KeyCode.V))
        {
            // Kiểm tra nếu video chưa chạy thì mới bật
            if (!myVideo.isPlaying)
            {
                myVideo.Play(); // Chạy hình
                myAudio.Play(); // Chạy tiếng
                Debug.Log("Video & Audio Playing...");
            }
        }
    }
}