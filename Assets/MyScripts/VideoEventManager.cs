using UnityEngine;
using UnityEngine.Video; // <--- Phải có dòng này
using UnityEngine.SceneManagement; // Dùng nếu muốn chuyển cảnh

public class VideoEventManager : MonoBehaviour
{
    private VideoPlayer myVideo;

    void Start()
    {
        myVideo = GetComponent<VideoPlayer>();

        // Cú pháp đăng ký sự kiện:
        // Khi video chạy đến điểm cuối (loopPointReached) -> Gọi hàm OnVideoFinished
        myVideo.loopPointReached += OnVideoFinished;
    }

    // Hàm này sẽ tự động chạy khi video hết
    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video đã kết thúc!");

        // Ví dụ: Hiện thông báo hoặc chuyển cảnh
        // SceneManager.LoadScene("GamePlay"); 
    }

    // Lưu ý: Hủy đăng ký khi object bị hủy để tránh lỗi
    void OnDestroy()
    {
        if (myVideo != null)
            myVideo.loopPointReached -= OnVideoFinished;
    }
}