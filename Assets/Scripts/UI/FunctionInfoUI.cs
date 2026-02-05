using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FunctionInfoUI : MonoBehaviour
{
    [SerializeField]
    private GameObject _onIcon;

    [SerializeField]
    private GameObject _offIcon;

    [SerializeField]
    private Image _colorImage;

    [SerializeField]
    private TextMeshProUGUI _functionText;

    private GraphsManager _graphsManager;
    private SelectionSystem _selectionSystem;

    private bool _isVisible = true;

    private void Awake()
    {
        _graphsManager = FindObjectOfType<GraphsManager>();
        _selectionSystem = FindObjectOfType<SelectionSystem>();
    }

    public void ToggleVisibility()
    {
        _isVisible = !_isVisible;
        
        if(_isVisible)
        {
            _onIcon.SetActive(true);
            _offIcon.SetActive(false);
        }
        else
        {
            _onIcon.SetActive(false);
            _offIcon.SetActive(true);
        }

        _graphsManager.ChangeVisibility(this, _isVisible);
    }

    public void EditButtonClicked()
    {
        _selectionSystem.CurrentSelected = _graphsManager.FunctionInfoUIToGraph(this);
        EventSystem.Instance.InvokeShowFunctionDetailsRequested();
    }

    public void AnalysisButtonClicked()
    {
        _selectionSystem.CurrentSelected = _graphsManager.FunctionInfoUIToGraph(this);
        EventSystem.Instance.InvokeShowFunctionAnalysisRequested();
    }

    public void SetData()
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            _functionText.text = currentGraph.GetName();
            _colorImage.color = currentGraph.GetCurrentColor();
        }
    }
}
