using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputManager : MonoBehaviour
{
    [SerializeField]
    private GraphsManager _graphsManager;

    [SerializeField]
    private RectTransform _funtionInfoParent;

    [SerializeField]
    private FunctionInfoUI _functionInfoPrefab;

    [SerializeField]
    private TMP_InputField _functionInputField;

    [SerializeField]
    private Image _colorImage;

    [SerializeField]
    private Slider _slider;

    private void Start()
    {
        EventSystem.Instance.NewColorSelected += ColorSelected;
    }

    private void OnDestroy()
    {
        EventSystem.Instance.NewColorSelected -= ColorSelected;
    }

    public void OpenFunctionDetailsClicked()
    {
        EventSystem.Instance.InvokeShowFunctionDetailsRequested();
    }

    public void AddNewFunctionClicked()
    {
        EventSystem.Instance.InvokeAddNewFunctionRequested(_functionInputField.text);
        _functionInputField.text = "";
    }

    public FunctionInfoUI AddNewFunctionInfo()
    {
        FunctionInfoUI newFunctionInfo = Instantiate(_functionInfoPrefab, _funtionInfoParent);
        newFunctionInfo.transform.SetSiblingIndex(0);
        newFunctionInfo.SetData();

        return newFunctionInfo;
    }

    public void ColorPickerClicked()
    {
        _graphsManager.SetColorPicker();
    }

    public void ColorSelected(Color color)
    {
        _colorImage.color = new Color(color.r, color.g, color.b, 1f);
    }

    public void SliderValueChanged()
    {
        _graphsManager.ChangeTransparency(_slider.value);
    }

    public void DeleteGraphClicked()
    {
        EventSystem.Instance.InvokeDeleteFunctionRequested();
    }

    public void SaveGraphClicked()
    {
        EventSystem.Instance.InvokeSaveFunctionRequested();
    }
}
