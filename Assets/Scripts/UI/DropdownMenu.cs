using TMPro;
using UnityEngine;

public class DropdownMenu : MonoBehaviour
{
    [SerializeField]
    private FunctionAnalysisMenu _functionAnalysisMenu;

    [SerializeField]
    private TMP_Dropdown _variableDropdown;

    [SerializeField]
    private TMP_Dropdown _LimitTendsToDropdown;

    public void DerivativeDropdownValueChanged()
    {
        int selectedIndex = _variableDropdown.value;
        string variableToSolveFor = _variableDropdown.options[selectedIndex].text;

        _functionAnalysisMenu.FindDerivativeClicked(variableToSolveFor);
    }

    public void IntegralDropdownValueChanged()
    {
        int selectedIndex = _variableDropdown.value;
        string variableToSolveFor = _variableDropdown.options[selectedIndex].text;

        _functionAnalysisMenu.FindIntegralClicked(variableToSolveFor);
    }

    public void LimitDropdownValueChanged()
    {
        int selectedIndex_variable = _variableDropdown.value;
        string variableToSolveFor = _variableDropdown.options[selectedIndex_variable].text;

        int selectedIndex_limit = _LimitTendsToDropdown.value;
        string limitTendsTo = _LimitTendsToDropdown.options[selectedIndex_limit].text;
        
        _functionAnalysisMenu.FindLimitClicked(variableToSolveFor, limitTendsTo);
    }
}
