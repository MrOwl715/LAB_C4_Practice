using UnityEngine;
using UnityEngine.Video; // <--- QUAN TRỌNG: Phải có dòng này mới dùng được Video

public class VideoController : MonoBehaviour
{
    private VideoPlayer myVideo;

    void Start()
    {
        myVideo = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        // Nhấn phím V để phát video
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (!myVideo.isPlaying)
            {
                myVideo.Play();
                Debug.Log("Đang chiếu phim!");
            }
        }
    }
}