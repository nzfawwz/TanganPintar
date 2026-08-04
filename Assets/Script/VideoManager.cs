using UnityEngine;
using UnityEngine.Video;

public class VideoManager : MonoBehaviour
{
    public static VideoManager Instance;

    private VideoPlayer currentPlaying;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayVideo(VideoPlayer newVideo)
    {
        if (newVideo == null)
            return;

        Debug.Log("PLAY VIDEO -> " + newVideo.clip.name);

        if (currentPlaying != null && currentPlaying != newVideo)
        {
            Debug.Log("STOP PREVIOUS -> " + currentPlaying.clip.name);

            currentPlaying.Stop();
            currentPlaying.frame = 0;
        }

        currentPlaying = newVideo;

        currentPlaying.Stop();
        currentPlaying.frame = 0;
        currentPlaying.Play();
    }

    public void StopVideo(VideoPlayer video)
    {
        if (video == null)
            return;

        Debug.Log("STOP VIDEO -> " + video.clip.name);

        video.Stop();
        video.frame = 0;

        if (currentPlaying == video)
        {
            currentPlaying = null;
        }
    }

    public void StopAllVideos()
    {
        VideoPlayer[] videos = FindObjectsOfType<VideoPlayer>();

        foreach (VideoPlayer vp in videos)
        {
            vp.Stop();
            vp.frame = 0;
        }

        currentPlaying = null;

        Debug.Log("STOP ALL VIDEOS");
    }
}