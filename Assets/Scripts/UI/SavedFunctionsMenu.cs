using UnityEngine;

public class SavedFunctionsMenu : MonoBehaviour
{
    [SerializeField]
    private SavedFunctionInfoUI _savedFunctionInfoUIPrefab;

    [SerializeField]
    private RectTransform _savedFunctionsParent;

    [SerializeField]
    private RectTransform _noSavedDataWindow;

    public void LoadData(Function[] functions, Color[] colors)
    {
        for (int i = 0; i < functions.Length; i++)
        {
            SavedFunctionInfoUI savedFunctionInfoUI = Instantiate(_savedFunctionInfoUIPrefab, _savedFunctionsParent);
            savedFunctionInfoUI.SetData(functions[i], colors[i]);
        }
    }
    
    public void NoSavedData()
    {
        _noSavedDataWindow.gameObject.SetActive(true);
    }
}
