using UnityEngine;
using RenderHeads.Media.AVProVideo;
using System.IO;

public class AVProDisplay1Controller : MonoBehaviour
{
    public MediaPlayer mediaPlayer;

    [Header("Default Video")]
    public string defaultFolder = "Default";
    public string defaultVideo = "idle.mp4";

    private string pendingPath;

    void Awake()
    {
        mediaPlayer.Events.AddListener(OnMediaEvent);
    }

    void Start()
    {
        PlayDefault();
    }

    public void PlayDefault()
    {
        string path = BuildPath(defaultFolder, defaultVideo);
        Open(path);
    }

    public void PlayFromPanel(string folder, int index)
    {
        string path = BuildPath(folder, index + ".mp4");
        Open(path);
    }

    private void Open(string path)
    {
        if (pendingPath == path)
            return;

        pendingPath = path;

        mediaPlayer.Stop();
        mediaPlayer.CloseMedia();

        mediaPlayer.OpenMedia(
            MediaPathType.AbsolutePathOrURL,
            path,
            false   
        );
    }

    private void OnMediaEvent(MediaPlayer mp, MediaPlayerEvent.EventType eventType, ErrorCode error)
    {
        if (eventType == MediaPlayerEvent.EventType.ReadyToPlay)
        {
            mp.Play();  
        }
    }

    private string BuildPath(string folder, string file)
    {
        return Path.Combine(
            Application.streamingAssetsPath,
            "Videos",
            folder,
            file
        );
    }
}
