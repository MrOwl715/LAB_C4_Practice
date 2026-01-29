using UnityEngine;

public class AudioController : MonoBehaviour
{
    // Biến để chứa component AudioSource
    private AudioSource myAudio;

    void Start()
    {
        // Tự động tìm AudioSource gắn trên cùng object này
        myAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        // 1. Nhấn phím Space để Play
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myAudio.Play();
            Debug.Log("Đang phát nhạc!");
        }

        // 2. Nhấn phím S để Stop
        if (Input.GetKeyDown(KeyCode.S))
        {
            myAudio.Stop();
            Debug.Log("Đã tắt nhạc!");
        }
    }
}