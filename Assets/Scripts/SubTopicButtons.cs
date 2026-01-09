using UnityEngine;
using UnityEngine.EventSystems;

public class SubPanelVideoButton : MonoBehaviour, IPointerDownHandler
{
    [Header("Video Source")]
    public string folderName;   
    public int videoIndex;     

    [Header("Video Controller")]
    public AVProDisplay1Controller videoController;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (videoController == null)
        {
            Debug.LogError("AVProDisplay1Controller not assigned!");
            return;
        }

        videoController.PlayFromPanel(folderName, videoIndex);
    }
}
