using UnityEngine;
using UnityEngine.Video;
using Vuforia;

public class MarkerVideoController : DefaultObserverEventHandler
{
    private VideoPlayer videoPlayer;

    protected override void Start()
    {
        base.Start();
        videoPlayer = GetComponentInChildren<VideoPlayer>();
    }

    protected override void OnTrackingFound()
    {
        base.OnTrackingFound();

        Debug.Log("FOUND -> " + gameObject.name);

        if (videoPlayer != null)
        {
            VideoManager.Instance.PlayVideo(videoPlayer);
        }
    }

    protected override void OnTrackingLost()
    {
        base.OnTrackingLost();

        Debug.Log("LOST -> " + gameObject.name);

        if (videoPlayer != null)
        {
            VideoManager.Instance.StopVideo(videoPlayer);
        }
    }
}