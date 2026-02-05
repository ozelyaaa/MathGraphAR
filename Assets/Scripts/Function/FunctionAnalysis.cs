using AngouriMath;
using AngouriMath.Extensions;
using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using static AngouriMath.Entity.Set;

public class FunctionAnalysis : MonoBehaviour
{
    [SerializeField]
    private FunctionAnalysisMenu _functionAnalysisMenu;

    public const string NoSuchVariableExistsInFunction = "NoSuchVariableExistsInFunction";
    public const string ImplicitFunctionProvided = "ImplicitFunctionProvided";

    private void OnDerivativeCalculated(string result)
    {
        _functionAnalysisMenu.OnDerivativeFound(result);
    }

    private void OnIntegralCalculated(string result)
    {
        _functionAnalysisMenu.OnIntegralFound(result);
    }

    private void OnLimitCalculated(string result)
    {
        _functionAnalysisMenu.OnLimitFound(result);
    }

    public IEnumerator GetDerivative(string function, string varToSolveFor)
    {
        string answer = NoSuchVariableExistsInFunction;

        if (varToSolveFor == "x")
        {
            var expr = function.Solve("y");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Differentiate("x").Simplify().Stringize();
                    OnDerivativeCalculated(answer);
                    yield break;
                }
            }

            expr = function.Solve("z");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Differentiate("x").Simplify().Stringize();
                    OnDerivativeCalculated(answer);
                    yield break;
                }
            }

            OnDerivativeCalculated(ImplicitFunctionProvided);
        }
        else if (varToSolveFor == "y")
        {
            var expr = function.Solve("z");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Differentiate("y").Simplify().Stringize();
                    OnDerivativeCalculated(answer);
                    yield break;
                }
            }

            expr = function.Solve("x");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Differentiate("y").Simplify().Stringize();
                    OnDerivativeCalculated(answer);
                    yield break;
                }
            }

            OnDerivativeCalculated(ImplicitFunctionProvided);
        }
        else if (varToSolveFor == "z")
        {
            var expr = function.Solve("y");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Differentiate("z").Simplify().Stringize();
                    OnDerivativeCalculated(answer);
                    yield break;
                }
            }

            expr = function.Solve("x");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Differentiate("z").Simplify().Stringize();
                    OnDerivativeCalculated(answer);
                    yield break;
                }
            }

            OnDerivativeCalculated(ImplicitFunctionProvided);
        }
        else
            OnDerivativeCalculated(answer);
    }

    public IEnumerator GetIntegral(string function, string varToSolveFor)
    {
        string answer = NoSuchVariableExistsInFunction;

        if (varToSolveFor == "x")
        {
            var expr = function.Solve("y");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Integrate("x").Simplify().Stringize();
                    OnIntegralCalculated(answer);
                    yield break;
                }
            }

            expr = function.Solve("z");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Integrate("x").Simplify().Stringize();
                    OnIntegralCalculated(answer);
                    yield break;
                }
            }

            OnIntegralCalculated(ImplicitFunctionProvided);
        }
        else if (varToSolveFor == "y")
        {
            var expr = function.Solve("z");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Integrate("y").Simplify().Stringize();
                    OnIntegralCalculated(answer);
                    yield break;
                }
            }

            expr = function.Solve("x");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Integrate("y").Simplify().Stringize();
                    OnIntegralCalculated(answer);
                    yield break;
                }
            }

            OnIntegralCalculated(ImplicitFunctionProvided);
        }
        else if (varToSolveFor == "z")
        {
            var expr = function.Solve("y");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Integrate("z").Simplify().Stringize();
                    OnIntegralCalculated(answer);
                    yield break;
                }
            }

            expr = function.Solve("x");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    answer = root.Integrate("z").Simplify().Stringize();
                    OnIntegralCalculated(answer);
                    yield break;
                }
            }

            OnIntegralCalculated(ImplicitFunctionProvided);
        }
        else
            OnIntegralCalculated(answer);
    }

    public void FindLimit(string function, string varToSolveFor, string valueLimitTendsTo)
    {
        string answer = NoSuchVariableExistsInFunction;

        if (valueLimitTendsTo == "+∞")
            valueLimitTendsTo = "+oo";
        else if (valueLimitTendsTo == "-∞")
            valueLimitTendsTo = "-oo";

        if (varToSolveFor == "x")
        {
            var expr = function.Solve("y");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    if (valueLimitTendsTo == "0")
                    {
                        var answer0 = root.Substitute("x", 0).Simplify().Stringize();
                        OnLimitCalculated(answer0);
                        return;
                    }

                    var potential_answer = root.Limit(varToSolveFor, valueLimitTendsTo);
                    if (potential_answer.GetType() == typeof(Entity.Limitf))
                    {
                        OnLimitCalculated("infinity");
                        return;
                    }
                    
                    answer = potential_answer.Simplify().Stringize();
                    OnLimitCalculated(answer);
                    return;
                }
            }

            expr = function.Solve("z");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    if (valueLimitTendsTo == "0")
                    {
                        var answer0 = root.Substitute("x", 0).Simplify().Stringize();
                        OnLimitCalculated(answer0);
                        return;
                    }

                    var potential_answer = root.Limit(varToSolveFor, valueLimitTendsTo);
                    if (potential_answer.GetType() == typeof(Entity.Limitf))
                    {
                        OnLimitCalculated("infinity");
                        return;
                    }

                    answer = potential_answer.Simplify().Stringize();
                    OnLimitCalculated(answer);
                    return;
                }
            }

            OnLimitCalculated(ImplicitFunctionProvided);
        }
        else if (varToSolveFor == "y")
        {
            var expr = function.Solve("z");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    if (valueLimitTendsTo == "0")
                    {
                        var answer0 = root.Substitute("y", 0).Simplify().Stringize();
                        OnLimitCalculated(answer0);
                        return;
                    }

                    var potential_answer = root.Limit(varToSolveFor, valueLimitTendsTo);
                    if (potential_answer.GetType() == typeof(Entity.Limitf))
                    {
                        OnLimitCalculated("infinity");
                        return;
                    }

                    answer = potential_answer.Simplify().Stringize();
                    OnLimitCalculated(answer);
                    return;
                }
            }

            expr = function.Solve("x");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    if (valueLimitTendsTo == "0")
                    {
                        var answer0 = root.Substitute("y", 0).Simplify().Stringize();
                        OnLimitCalculated(answer0);
                        return;
                    }

                    var potential_answer = root.Limit(varToSolveFor, valueLimitTendsTo);
                    if (potential_answer.GetType() == typeof(Entity.Limitf))
                    {
                        OnLimitCalculated("infinity");
                        return;
                    }

                    answer = potential_answer.Simplify().Stringize();
                    OnLimitCalculated(answer);
                    return;
                }
            }

            OnLimitCalculated(ImplicitFunctionProvided);
        }
        else if (varToSolveFor == "z")
        {
            var expr = function.Solve("y");
            FiniteSet finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    if (valueLimitTendsTo == "0")
                    {
                        var answer0 = root.Substitute("z", 0).Simplify().Stringize();
                        OnLimitCalculated(answer0);
                        return;
                    }

                    var potential_answer = root.Limit(varToSolveFor, valueLimitTendsTo);
                    if (potential_answer.GetType() == typeof(Entity.Limitf))
                    {
                        OnLimitCalculated("infinity");
                        return;
                    }

                    answer = potential_answer.Simplify().Stringize();
                    OnLimitCalculated(answer);
                    return;
                }
            }

            expr = function.Solve("x");
            finiteSet = (FiniteSet)expr;

            if (finiteSet.Count == 1)
            {
                foreach (var root in finiteSet)
                {
                    if (valueLimitTendsTo == "0")
                    {
                        var answer0 = root.Substitute("z", 0).Simplify().Stringize();
                        OnLimitCalculated(answer0);
                        return;
                    }

                    var potential_answer = root.Limit(varToSolveFor, valueLimitTendsTo);
                    if (potential_answer.GetType() == typeof(Entity.Limitf))
                    {
                        OnLimitCalculated("infinity");
                        return;
                    }

                    answer = potential_answer.Simplify().Stringize();
                    OnLimitCalculated(answer);
                    return;
                }
            }

            OnLimitCalculated(ImplicitFunctionProvided);
        }
        else
            OnLimitCalculated(answer);
    }
}
