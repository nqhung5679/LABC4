using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer vp;
    public string nextSceneName;

    private void OnEnable()
    {
        vp.loopPointReached += OnVideoFinished;
    }

    private void OnDisable()
    {
        vp.loopPointReached -= OnVideoFinished;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            Debug.Log("Đã nhấn phím V");

            if (vp.isPlaying)
            {
                vp.Pause();
            }
            else
            {
                vp.Play();
            }

            Debug.Log("Trạng thái Video: " + vp.isPlaying);
        }
    }

    private void OnVideoFinished(VideoPlayer player)
    {
        SceneManager.LoadScene(nextSceneName);
    }

    public void OnSkipClick()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
