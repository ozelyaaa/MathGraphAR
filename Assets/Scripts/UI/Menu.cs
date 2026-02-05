using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private Button _markerDetectionBtn;
    [SerializeField] private Button _surfaceDetectionBtn;
    [SerializeField] private Button _exitBtn;

    private void Awake()
    {
        _markerDetectionBtn.onClick.AddListener(EnterMarkerDetectionWindow);
        _surfaceDetectionBtn.onClick.AddListener(EnterSurfaceDetectionWindow);
        _exitBtn.onClick.AddListener(ExitApp);
    }

    private void EnterMarkerDetectionWindow()
    {
        SceneManager.LoadScene(1);
    }

    private void EnterSurfaceDetectionWindow()
    {
        SceneManager.LoadScene(2);
    }

    private void ExitApp()
    {
        Application.Quit();
    }
}
