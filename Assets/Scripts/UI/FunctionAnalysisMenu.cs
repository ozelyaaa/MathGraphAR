using TMPro;
using UnityEngine;

public class FunctionAnalysisMenu : MonoBehaviour
{
    public RectTransform rectTransform;

    [SerializeField]
    private FunctionAnalysis _functionAnalysis;

    [SerializeField]
    private SelectionSystem _selectionSystem;

    [SerializeField]
    private TextMeshProUGUI _functionText;

    [SerializeField]
    private TextMeshProUGUI _derivativeResult;

    [SerializeField]
    private TextMeshProUGUI _integralResult;

    [SerializeField]
    private TextMeshProUGUI _limitResult;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnDerivativeFound(string result)
    {
        if (result == FunctionAnalysis.ImplicitFunctionProvided)
        {
            _derivativeResult.text = "На данный момент приложение не поддерживает расчет производной для <b>неявных функций</b>";
        }
        else if (result == FunctionAnalysis.NoSuchVariableExistsInFunction)
        {
            _derivativeResult.text = "Введена несуществующая переменная";
        }
        else
        {
            _derivativeResult.text = result;
        }
    }

    public void OnIntegralFound(string result)
    {
        if (result == FunctionAnalysis.ImplicitFunctionProvided)
        {
            _integralResult.text = "На данный момент приложение не поддерживает расчет интеграла для <b>неявных функций</b>";
        }
        else if (result == FunctionAnalysis.NoSuchVariableExistsInFunction)
        {
            _integralResult.text = "Введена несуществующая переменная";
        }
        else
        {
            _integralResult.text = result;
        }
    }

    public void OnLimitFound(string result)
    {
        if (result == FunctionAnalysis.ImplicitFunctionProvided)
        {
            _limitResult.text = "На данный момент приложение не поддерживает расчет лимитов для <b>неявных функций</b>";
        }
        else if (result == FunctionAnalysis.NoSuchVariableExistsInFunction)
        {
            _limitResult.text = "Введена несуществующая переменная";
        }
        else
        {
            if (result == "infinity")
                _limitResult.text = "∞";
            else if (result == "NaN")
                _limitResult.text = "Предела не существует";
            else
                _limitResult.text = result;
        }
    }

    public void SetData()
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            _functionText.text = currentGraph.GetName();
        }
    }

    public void FindDerivativeClicked(string varToSolveFor)
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            StartCoroutine(_functionAnalysis.GetDerivative(currentGraph.GetName(), varToSolveFor));
        }
    }

    public void FindIntegralClicked(string varToSolveFor)
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            StartCoroutine(_functionAnalysis.GetIntegral(currentGraph.GetName(), varToSolveFor));
        }
    }

    public void FindLimitClicked(string varToSolveFor, string limitTendsTo)
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            _functionAnalysis.FindLimit(currentGraph.GetName(), varToSolveFor, limitTendsTo);
        }
    }
}
