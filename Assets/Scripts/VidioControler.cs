using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VidioControler: MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName = "Level1"; // Ganti dengan nama scene Level 1 kamu


 
    void Start()
    {
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextSceneName);
    }
}