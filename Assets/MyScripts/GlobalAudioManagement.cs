using UnityEngine;

public class GlobalAudioManager : MonoBehaviour
{
    // Biến lưu trạng thái để kiểm tra (không bắt buộc nhưng giúp dễ debug)
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
        // --- 1. MUTE / UNMUTE (Phím M) ---
        // AudioListener.volume nhận giá trị từ 0.0 (tắt) đến 1.0 (max)
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted; // Đảo ngược trạng thái

            if (isMuted)
            {
                AudioListener.volume = 0; // Tắt toàn bộ tiếng
                Debug.Log("Game Muted (Tắt tiếng)");
            }
            else
            {
                AudioListener.volume = 1; // Bật lại tiếng bình thường
                Debug.Log("Game Unmuted (Bật tiếng)");
            }
        }

        // --- 2. PAUSE / RESUME (Phím P) ---
        // AudioListener.pause sẽ làm đông cứng mọi âm thanh đang chạy
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused; // Đảo ngược trạng thái

            AudioListener.pause = isPaused;

            if (isPaused) Debug.Log("Audio Paused (Tạm dừng)");
            else Debug.Log("Audio Resumed (Tiếp tục)");
        }
    }
}