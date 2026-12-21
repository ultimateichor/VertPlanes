using UnityEngine;

public class ARInfoPanelController : MonoBehaviour
{
    [SerializeField] private GameObject aboutMeButton;
    [SerializeField] private GameObject infoPanel;

    private void Start()
    {
        ClosePanel();
    }

    public void OpenPanel()
    {
        infoPanel.SetActive(true);
        aboutMeButton.SetActive(false);
    }

    public void ClosePanel()
    {
        infoPanel.SetActive(false);
        aboutMeButton.SetActive(true);
    }
}
