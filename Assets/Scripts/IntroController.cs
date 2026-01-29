using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections; // Cần thiết cho Coroutine

public class IntroController : MonoBehaviour
{
    [Header("--- MEDIA SETTINGS ---")]
    public VideoPlayer videoPlayer;
    public AudioSource audioSource;
    public string nextSceneName = "GameplayScene"; // Tên scene muốn chuyển tới

    [Header("--- UI SETTINGS ---")]
    public RawImage displayScreen;  // Màn hình chiếu video
    public Image blackFader;        // Tấm màn đen che phủ
    public GameObject skipButton;   // Nút Skip

    private bool isSkipping = false; // Biến cờ để chống spam nút click

    void Start()
    {
        // 1. Setup trạng thái ban đầu
        // Màn hình đen che kín hết
        blackFader.color = new Color(0, 0, 0, 1);
        blackFader.gameObject.SetActive(true);

        skipButton.SetActive(false); // Chưa hiện nút Skip vội

        // 2. Chuẩn bị Video (Pre-load)
        // Khi nào load xong thì gọi hàm OnVideoReady
        videoPlayer.prepareCompleted += OnVideoReady;
        videoPlayer.loopPointReached += OnVideoEnd;

        videoPlayer.Prepare(); // Ra lệnh tải video vào RAM
    }

    // --- SỰ KIỆN: VIDEO ĐÃ TẢI XONG ---
    void OnVideoReady(VideoPlayer vp)
    {
        // Bắt đầu hiệu ứng: Màn đen mờ dần -> Lộ ra Video
        StartCoroutine(FadeInSequence());
    }

    IEnumerator FadeInSequence()
    {
        // Bật màn hình sáng lên, Phát Video + Nhạc
        displayScreen.color = Color.white;
        videoPlayer.Play();
        audioSource.Play();

        // Giảm độ mờ của màn đen từ 1 xuống 0
        float alpha = 1f;
        while (alpha > 0)
        {
            alpha -= Time.deltaTime; // Fade trong khoảng 1 giây
            blackFader.color = new Color(0, 0, 0, alpha);
            yield return null; // Đợi frame tiếp theo
        }

        // Hiện nút Skip
        skipButton.SetActive(true);
    }

    // --- SỰ KIỆN: HẾT VIDEO ---
    void OnVideoEnd(VideoPlayer vp)
    {
        GoToGame();
    }

    // --- SỰ KIỆN: BẤM NÚT SKIP ---
    public void OnClick_Skip()
    {
        GoToGame();
    }

    // --- HÀM CHUYỂN CẢNH (FADE OUT) ---
    void GoToGame()
    {
        if (isSkipping) return; // Nếu đang chuyển rồi thì thôi
        isSkipping = true;

        StartCoroutine(FadeOutAndLoad());
    }

    IEnumerator FadeOutAndLoad()
    {
        skipButton.SetActive(false); // Ẩn nút skip cho đẹp

        // Tăng độ mờ màn đen từ 0 lên 1 (Tối dần)
        // Đồng thời giảm âm lượng nhạc
        float alpha = 0f;
        float startVolume = audioSource.volume;

        while (alpha < 1)
        {
            alpha += Time.deltaTime * 1.5f; // Tốc độ fade out (nhanh hơn fade in chút)
            blackFader.color = new Color(0, 0, 0, alpha);

            // Giảm nhạc theo độ tối màn hình
            audioSource.volume = Mathf.Lerp(startVolume, 0, alpha);

            yield return null;
        }

        // Màn hình đã đen kịt -> Load Scene
        SceneManager.LoadScene(nextSceneName);
    }
}