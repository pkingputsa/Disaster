using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject openingPanel;
    public GameObject selectionPanel;

    void Start()
    {
    Debug.Log("SceneUIManager Start รัน");
    openingPanel.SetActive(true);
    selectionPanel.SetActive(false);  // ต้องซ่อนอันนี้ก่อน
}
    public void OnPlayButtonClick()
    {
        Debug.Log("OnPlayButtonClick ถูกเรียก!");
        openingPanel.SetActive(false);
        selectionPanel.SetActive(true);
    }
        public void LoadEarthquake()
    {
        SceneManager.LoadScene("Earthquake");
    }

    public void LoadStorm()
    {
        SceneManager.LoadScene("Storm");
    }

    public void LoadFlood()
    {
        SceneManager.LoadScene("Flood");
    }

    public void LoadFire()
    {
        SceneManager.LoadScene("Fire");
    }

    public void OnBackButtonClick()
    {
        selectionPanel.SetActive(false);
        openingPanel.SetActive(true);
    }

}