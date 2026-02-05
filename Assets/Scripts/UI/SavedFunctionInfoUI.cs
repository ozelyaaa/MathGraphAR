using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SavedFunctionInfoUI : MonoBehaviour
{
    [SerializeField]
    private Image _colorImage;

    [SerializeField]
    private TextMeshProUGUI _functionText;

    private Function _function;
    private Color _color;

    private GraphGenerator _graphGenerator;

    private void Start()
    {
        _graphGenerator = FindObjectOfType<GraphGenerator>();
    }

    public void AddSavedFunctionClicked()
    {
        if (_graphGenerator.AddGraph(_function, _color))
            return;

        EventSystem.Instance.InvokeFunctionAlreadyPresent();
    }

    public void DeleteSavedFunctionClicked()
    {
        Debug.Log("Deleted " +  _function.Name);
        DataPersistenceManager.Instance.DeleteGraph(transform.GetSiblingIndex());
        Destroy(gameObject);
    }

    public void SetData(Function function, Color color)
    {
        _function = function;
        _color = color;
        SetDataUI();
    }

    private void SetDataUI()
    {
        _colorImage.color = _color;
        _functionText.text = _function.Name;
    }
}
