using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement; // Dùng để chuyển Scene
using UnityEngine.UI; // Dùng cho Button

public class IntroManager : MonoBehaviour
{
    public VideoPlayer introVideo;
    public Button skipButton;
    public string gameSceneName = "GameScene"; // Tên scene muốn chuyển tới

    void Start()
    {
        // 1. Đăng ký sự kiện: Khi video hết -> Chuyển cảnh
        introVideo.loopPointReached += OnVideoEnd;

        // 2. Đăng ký sự kiện: Khi bấm nút Skip -> Chuyển cảnh
        skipButton.onClick.AddListener(SkipIntro);
    }

    // Hàm tự động gọi khi video chạy hết
    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video finished. Loading game...");
        LoadGamePlay();
    }

    // Hàm gọi khi bấm nút Skip
    void SkipIntro()
    {
        Debug.Log("Skipped intro.");
        LoadGamePlay();
    }

    // Logic chuyển cảnh chung
    void LoadGamePlay()
    {
        // Hủy đăng ký sự kiện để tránh lỗi bộ nhớ (Good practice)
        introVideo.loopPointReached -= OnVideoEnd;

        // Chuyển sang Scene chơi game
        SceneManager.LoadScene(gameSceneName);
    }
}