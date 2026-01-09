using UnityEngine;

public class ButtonGroupManager : MonoBehaviour
{
    private DualRawImageButton currentSelected;

    [Header("Mode")]
    [Tooltip("Enable this ONLY for the MAIN TOP PANEL")]
    public bool controlsPanels = false;

    [Header("Panel Switching (Main Panel Only)")]
    public PanelSwitcher panelSwitcher;

    public void Select(DualRawImageButton newSelection)
    {
        if (currentSelected == newSelection)
            return;

        if (currentSelected != null)
            currentSelected.SetNormal();

       
        currentSelected = newSelection;
        currentSelected.SetSelected();

        
        if (!controlsPanels || panelSwitcher == null)
            return;

        if (newSelection.hasSubPanel)
            panelSwitcher.ShowSubPanel(newSelection.panelId);
        else
            panelSwitcher.ShowMainPanel();
    }

    
    public void ResetSelection()
    {
        if (currentSelected != null)
            currentSelected.SetNormal();

        currentSelected = null;
    }
}
