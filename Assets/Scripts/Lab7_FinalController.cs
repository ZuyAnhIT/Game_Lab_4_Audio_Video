using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI; // Cần thiết để chỉnh màu RawImage

public class Lab7_FinalController : MonoBehaviour
{
    [Header("--- MEDIA ---")]
    public VideoPlayer myVideo;
    public AudioSource myAudio;

    [Header("--- UI ---")]
    public GameObject startButton;   // Nút Start
    public GameObject endGroup;      // Nhóm kết thúc (Chữ + Nút Replay)
    public RawImage displayScreen;   // Cái màn hình RawImage

    void Start()
    {
        // 1. Đăng ký sự kiện
        myVideo.prepareCompleted += OnVideoReady; // Khi tải xong
        myVideo.loopPointReached += OnVideoEnd;   // Khi hết phim

        // 2. Thiết lập trạng thái đầu game
        startButton.SetActive(true);      // Hiện nút Start
        endGroup.SetActive(false);        // Ẩn bảng kết thúc
        displayScreen.color = Color.black; // Màn hình tối đen
    }

    // --- HÀM 1: Gắn vào nút BẮT ĐẦU ---
    public void Click_Start()
    {
        Debug.Log("Đang tải video...");
        startButton.SetActive(false); // Giấu nút Start
        myVideo.Prepare();            // Ra lệnh tải video
    }

    // --- SỰ KIỆN TỰ ĐỘNG: Khi video tải xong ---
    void OnVideoReady(VideoPlayer vp)
    {
        Debug.Log("Video sẵn sàng!");
        displayScreen.color = Color.white; // Bật sáng màn hình để hiện video
        vp.Play();      // Chạy hình
        myAudio.Play(); // Chạy tiếng
    }

    // --- SỰ KIỆN TỰ ĐỘNG: Khi hết phim ---
    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Hết phim!");
        myAudio.Stop();           // Ngắt tiếng
        endGroup.SetActive(true); // Hiện bảng Replay
    }

    // --- HÀM 2: Gắn vào nút XEM LẠI ---
    public void Click_Replay()
    {
        endGroup.SetActive(false); // Giấu bảng Replay

        // Tua về đầu và chạy lại
        myVideo.frame = 0;
        myVideo.Play();
        myAudio.Play();
    }
}