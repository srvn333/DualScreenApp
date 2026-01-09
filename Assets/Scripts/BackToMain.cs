using UnityEngine;

public class BackToMainButton : MonoBehaviour
{
    public PanelSwitcher panelSwitcher;
    public ButtonGroupManager buttonGroup;

    public void GoBack()
    {
        panelSwitcher.ShowMainPanel();
        buttonGroup.ResetSelection();
    }
}
