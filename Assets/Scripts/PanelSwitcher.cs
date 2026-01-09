using UnityEngine;

public class PanelSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class PanelEntry
    {
        public string panelId;
        public GameObject panel;
    }

    public GameObject mainPanel;
    public PanelEntry[] subPanels;

    private GameObject currentSubPanel;

    void Start()
    {
        ShowMainPanel();
    }

    public void ShowSubPanel(string panelId)
    {
       
        mainPanel.SetActive(false);

        foreach (var p in subPanels)
        {
            bool active = p.panelId == panelId;

            
            if (!active && p.panel.activeSelf)
            {
                var group = p.panel.GetComponent<ButtonGroupManager>();
                if (group != null)
                    group.ResetSelection();
            }

            p.panel.SetActive(active);

            if (active)
                currentSubPanel = p.panel;
        }
    }

    public void ShowMainPanel()
    {
        
        if (currentSubPanel != null)
        {
            var group = currentSubPanel.GetComponent<ButtonGroupManager>();
            if (group != null)
                group.ResetSelection();

            currentSubPanel.SetActive(false);
            currentSubPanel = null;
        }

        
        foreach (var p in subPanels)
            p.panel.SetActive(false);

     
        mainPanel.SetActive(true);
    }
}
