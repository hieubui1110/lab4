using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroCutsceneController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public AudioSource bgmSource;
    public string gameplaySceneName = "GameplayScene";

    private bool isSkipped = false;

    void Awake()
    {
        // Đăng ký event
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    void Start()
    {
        videoPlayer.Prepare();
        bgmSource.Play();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        vp.Play();
    }

    // Video chạy hết
    void OnVideoFinished(VideoPlayer vp)
    {
        if (!isSkipped)
        {
            LoadGameplay();
        }
    }

    // Button Skip
    public void SkipIntro()
    {
        isSkipped = true;
        LoadGameplay();
    }

    void LoadGameplay()
    {
        bgmSource.Stop();
        SceneManager.LoadScene(gameplaySceneName);
    }

    void OnDestroy()
    {
        videoPlayer.prepareCompleted -= OnVideoPrepared;
        videoPlayer.loopPointReached -= OnVideoFinished;
    }
}
