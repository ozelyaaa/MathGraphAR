using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FunctionDetailsMenu : MonoBehaviour
{
    public RectTransform rectTransform;

    [SerializeField]
    private SelectionSystem _selectionSystem;

    [SerializeField]
    private TextMeshProUGUI _functionText;

    [SerializeField]
    private Slider _opacitySlider;

    [SerializeField]
    private TextMeshProUGUI _opacityValueText;

    [SerializeField]
    private Image _colorImage;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void SetData()
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            Color currentColor = currentGraph.GetCurrentColor();

            _functionText.text = currentGraph.GetName();
            _colorImage.color = new Color(currentColor.r, currentColor.g, currentColor.b, 1f);
            _opacitySlider.value = currentGraph.GetCurrentOpacity();
            _opacityValueText.text = currentGraph.GetCurrentOpacity().ToString();
        }
    }

    public void ChangeOpacityValueText()
    {
        _opacityValueText.text = Math.Round((decimal)_opacitySlider.value, 2).ToString();
    }
}
