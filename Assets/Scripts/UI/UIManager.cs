using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField]
    private RectTransform _functionsMenu;

    [SerializeField]
    private FunctionDetailsMenu _functionDetails;

    [SerializeField]
    private RectTransform _generalSettings;

    [SerializeField]
    private RectTransform _savedFunctions;

    [SerializeField]
    private FunctionAnalysisMenu _functionAnalysis;

    [SerializeField]
    private RectTransform _invalidInputWindow;

    [SerializeField]
    private RectTransform _functionAlreadySavedWindow;

    [SerializeField]
    private RectTransform _functionAlreadyPresentInTheSceneWindow;

    [Space]

    [SerializeField]
    private float _duration = 0.3f;

    private ARSession _arSession;

    private bool _isFunctionsMenuOpen;
    private bool _isFunctionDetailsOpen;
    private bool _isGeneralSettingsOpen;
    private bool _isSavedFunctionsOpen;
    private bool _isFunctionAnalysisOpen;

    private void Awake()
    {
        _arSession = FindObjectOfType<ARSession>();

        EventSystem.Instance.InvalidInputEntered += ShowInvalidInputWindow;
        EventSystem.Instance.ShowFunctionDetailsRequested += ToggleFunctionDetails;
        EventSystem.Instance.ShowFunctionAnalysisRequested += ToggleFunctionAnalysis;
        EventSystem.Instance.DeleteFunctionRequested += ToggleFunctionDetails;
        EventSystem.Instance.FunctionAlreadySaved += ShowFunctionAlreadySaved;
        EventSystem.Instance.FunctionAlreadyPresent += ShowFunctionAlreadyPresent;
    }

    private void OnDestroy()
    {
        EventSystem.Instance.InvalidInputEntered -= ShowInvalidInputWindow;
        EventSystem.Instance.ShowFunctionDetailsRequested -= ToggleFunctionDetails;
        EventSystem.Instance.ShowFunctionAnalysisRequested -= ToggleFunctionAnalysis;
        EventSystem.Instance.DeleteFunctionRequested -= ToggleFunctionDetails;
        EventSystem.Instance.FunctionAlreadySaved -= ShowFunctionAlreadySaved;
        EventSystem.Instance.FunctionAlreadyPresent -= ShowFunctionAlreadyPresent;
    }

    private void CloseAllWindows()
    {
        if (_isFunctionsMenuOpen)
            ToggleFunctionsMenu();

        if (_isFunctionDetailsOpen)
            ToggleFunctionDetails();

        if(_isGeneralSettingsOpen)
            ToggleGeneralSettings();

        if( _isSavedFunctionsOpen)
            ToggleSavedFunctions();

        if (_isFunctionAnalysisOpen)
            ToggleFunctionAnalysis();
    }

    public void ReturnToMenu()
    {
        // Add "Save Scene" option ? To save and load the graphs currently present in the scene
        _arSession.Reset();
        SceneManager.LoadScene(0);
    }

    public void ShowFunctionAlreadySaved()
    {
        _functionAlreadySavedWindow.gameObject.SetActive(true);
    }

    public void ShowFunctionAlreadyPresent()
    {
        _functionAlreadyPresentInTheSceneWindow.gameObject.SetActive(true);
    }

    public void ToggleFunctionsMenu()
    {
        if (!_isFunctionsMenuOpen)
            CloseAllWindows();

        Vector2 newAnchorPos = _isFunctionsMenuOpen ? new Vector2(0f, -1520f) : new Vector2(0f, 0f);
        _functionsMenu.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine);

        _isFunctionsMenuOpen = !_isFunctionsMenuOpen;
    }

    public void ToggleFunctionDetails()
    {
        Vector2 newAnchorPos;

        if (!_isFunctionDetailsOpen)
        {
            CloseAllWindows();
            newAnchorPos = new Vector2(0f, 0f);
            _functionDetails.gameObject.SetActive(true);
            _functionDetails.rectTransform.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine);

            _functionDetails.SetData();
        }
        else
        {
            newAnchorPos = new Vector2(0f, -1800f);
            _functionDetails.rectTransform.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine).onComplete += 
                () => _functionDetails.gameObject.SetActive(false);
        }

        _isFunctionDetailsOpen = !_isFunctionDetailsOpen;
    }

    public void ToggleGeneralSettings()
    {
        Vector2 newAnchorPos;

        if (!_isGeneralSettingsOpen)
        {
            CloseAllWindows();
            newAnchorPos = new Vector2(0f, 0f);
            _generalSettings.gameObject.SetActive(true);
            _generalSettings.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine);
        }
        else
        {
            newAnchorPos = new Vector2(0f, -1800f);
            _generalSettings.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine).onComplete +=
                () => _generalSettings.gameObject.SetActive(false);
        }

        _isGeneralSettingsOpen = !_isGeneralSettingsOpen;
    }

    public void ToggleSavedFunctions()
    {
        Vector2 newAnchorPos;

        if (!_isSavedFunctionsOpen)
        {
            CloseAllWindows();
            newAnchorPos = new Vector2(0f, 0f);
            _savedFunctions.gameObject.SetActive(true);
            _savedFunctions.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine);
        }
        else
        {
            newAnchorPos = new Vector2(0f, -1800f);
            _savedFunctions.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine).onComplete +=
                () => _savedFunctions.gameObject.SetActive(false);
        }

        _isSavedFunctionsOpen = !_isSavedFunctionsOpen;
    }

    public void ToggleFunctionAnalysis()
    {
        Vector2 newAnchorPos;

        if (!_isFunctionAnalysisOpen)
        {
            CloseAllWindows();
            newAnchorPos = new Vector2(0f, 0f);
            _functionAnalysis.gameObject.SetActive(true);
            _functionAnalysis.rectTransform.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine);

            _functionAnalysis.SetData();
        }
        else
        {
            newAnchorPos = new Vector2(0f, -1800f);
            _functionAnalysis.rectTransform.DOAnchorPos(newAnchorPos, _duration, false).SetEase(Ease.InOutSine).onComplete +=
                () => _functionAnalysis.gameObject.SetActive(false);
        }

        _isFunctionAnalysisOpen = !_isFunctionAnalysisOpen;
    }

    public void ShowInvalidInputWindow(string explanation)
    {
        _invalidInputWindow.gameObject.SetActive(true);
        TextMeshProUGUI text = _invalidInputWindow.GetComponentInChildren<TextMeshProUGUI>();

        if (explanation == "")
            explanation = "Неверно введена функция.\r\nПопробуйте ещё раз.";

        text.text = explanation;
    }
}

