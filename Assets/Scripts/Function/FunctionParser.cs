using UnityEngine;
using AngouriMath;
using AngouriMath.Extensions;
using System;
using System.Collections.Generic;
using System.Collections;

public class FunctionParser : MonoBehaviour
{
    private GraphGenerator _graphGenerator;

    [SerializeField]
    [Tooltip("Number of values used to calculate the function value for each axis")]
    private int _valuesToCalculate = 40;

    [SerializeField]
    private Vector3 _boundMax = new Vector3(5f, 5f, 5f);

    [SerializeField]
    private Vector3 _boundMin = new Vector3(-5f, -5f, -5f);

    private Entity.Variable variable = "n";
    private double _stepX;
    private double _stepY;
    private double _stepZ;

    private void Awake()
    {
        EventSystem.Instance.AddNewFunctionRequested += OnAddNewFunctionRequested;

        _graphGenerator = GetComponent<GraphGenerator>();

        _stepX = (double)(_boundMax.x - _boundMin.x) / _valuesToCalculate;
        _stepY = (double)(_boundMax.y - _boundMin.y) / _valuesToCalculate;
        _stepZ = (double)(_boundMax.z - _boundMin.z) / _valuesToCalculate;
    }

    private void OnDestroy()
    {
        EventSystem.Instance.AddNewFunctionRequested -= OnAddNewFunctionRequested;
    }

    private void OnAddNewFunctionRequested(string function)
    {
        if (IsValidFunction(function))
            StartCoroutine(CalculateFunctionValues(function));
        else
            EventSystem.Instance.InvokeInvalidInputEntered("");
    }

    private bool IsValidFunction(string function)
    {
        function = function.ToLower();

        if (function.Contains("z"))
        {
            variable = "z";
        }
        else if (function.Contains("y"))
        {
            variable = "y";
        }
        else if (function.Contains("x"))
        {
            variable = "x";
        }
        else
            return false;

        try
        {
            var result = function.Solve(variable);
        }
        catch (Exception e)
        {
            Debug.Log("Invalid input. Reason: " + e);
            return false;
        }

        return true;
    }

    IEnumerator CalculateFunctionValues(string function)
    {
        List<Vector3> points = new List<Vector3>();
        
        if (variable == "z")
        {
            for (int i = 0; i <= _valuesToCalculate; i++)
            {
                float x = (float)(_boundMin.x + i * _stepX);
                for (int j = 0; j <= _valuesToCalculate; j++)
                {
                    float y = (float)(_boundMin.y + j * _stepY);
                    Entity expr = function.Substitute("x", x).Substitute("y", y);
                    var solutions = expr.Solve("z");

                    if (solutions is Entity.Set.FiniteSet finiteSet)
                    {
                        foreach (var root in finiteSet)
                        {
                            if (root.EvalNumerical().GetType() == typeof(Entity.Number.Complex))
                                break;

                            double answer = root.EvalNumerical().ToNumerics().Real;
                            float float_answer = Convert.ToSingle(answer);
                            float z = (float)Math.Round(float_answer, 3);

                            if (z < _boundMin.z * 2 || z > _boundMax.z * 2)
                            {
                                break;
                            }

                            Vector3 point = new Vector3(x, y, z);
                            points.Add(point);
                        }
                    }
                    yield return null;
                }
            }
        }
        else if (variable == "y")
        {
            for (int i = 0; i <= _valuesToCalculate; i++)
            {
                float x = (float)(_boundMin.x + i * _stepX);
                for (int j = 0; j <= _valuesToCalculate; j++)
                {
                    float z = (float)(_boundMin.z + j * _stepZ);
                    Entity expr = function.Substitute("x", x);
                    var solutions = expr.Solve("y");

                    if (solutions is Entity.Set.FiniteSet finiteSet)
                    {
                        foreach (var root in finiteSet)
                        {
                            if (root.EvalNumerical().GetType() == typeof(Entity.Number.Complex))
                                break;

                            double answer = root.EvalNumerical().ToNumerics().Real;
                            float float_answer = Convert.ToSingle(answer);
                            float y = (float)Math.Round(float_answer, 3);

                            if (y < _boundMin.y * 2 || y > _boundMax.y * 2)
                            {
                                break;
                            }

                            Vector3 point = new Vector3(x, y, z);
                            points.Add(point);
                        }
                    }
                    yield return null;
                }
            }
        }
        else
        {
            for (int i = 0; i <= _valuesToCalculate; i++)
            {
                float y = (float)(_boundMin.y + i * _stepY);
                for (int j = 0; j <= _valuesToCalculate; j++)
                {
                    float z = (float)(_boundMin.z + j * _stepZ);
                    Entity expr = function;
                    var solutions = expr.Solve("x");

                    if (solutions is Entity.Set.FiniteSet finiteSet)
                    {
                        foreach (var root in finiteSet)
                        {
                            if (root.EvalNumerical().GetType() == typeof(Entity.Number.Complex))
                                break;

                            double answer = root.EvalNumerical().ToNumerics().Real;
                            float float_answer = Convert.ToSingle(answer);
                            float x = (float)Math.Round(float_answer, 3);

                            if (x < _boundMin.x * 2 || y > _boundMax.x * 2)
                            {
                                break;
                            }

                            Vector3 point = new Vector3(x, y, z);
                            points.Add(point);
                        }
                    }
                    yield return null;
                }
            }
        }
        
        OnFunctionValuesCalculated(new Function(function, points));
    }

    private void OnFunctionValuesCalculated(Function function)
    {
        if(function.Points.Count == 0)
        {
            EventSystem.Instance.InvokeInvalidInputEntered(function.Name + " не имеет решений или его значения выходят за пределы системы координат");
            return;
        }

        _graphGenerator.Generate(function);
    }
}
