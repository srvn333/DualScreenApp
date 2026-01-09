using UnityEngine;
using UnityEngine.UI;

public class DualRawImageButton : MonoBehaviour
{
    public RawImage image1;
    public RawImage image2;

    public Color normalColor = Color.white;
    public Color selectedColor = new Color(0.6f, 0.8f, 1f);

    public bool hasSubPanel = true;
    public string panelId;

    private ButtonGroupManager group;

    void Awake()
    {
        group = GetComponentInParent<ButtonGroupManager>();
        SetNormal();
    }

    public void OnClick()
    {
        if (group != null)
            group.Select(this);
    }

    public void SetSelected()
    {
        if (image1) image1.color = selectedColor;
        if (image2) image2.color = selectedColor;
    }

    public void SetNormal()
    {
        if (image1) image1.color = normalColor;
        if (image2) image2.color = normalColor;
    }
}
