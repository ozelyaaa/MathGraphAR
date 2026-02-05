using System;
using UnityEngine;

public class EventSystem : MonoBehaviour
{
    public static EventSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public event Action<string> AddNewFunctionRequested;
    public event Action DeleteFunctionRequested;
    public event Action SaveFunctionRequested;
    public event Action<string> InvalidInputEntered;
    public event Action NewGraphSelected;
    public event Action GraphDeselected;
    public event Action ShowFunctionDetailsRequested;
    public event Action ShowFunctionAnalysisRequested;
    public event Action<Color> NewColorSelected;
    public event Action<CoordinateSystem> CoordinateSystemSpawned;
    public event Action FunctionAlreadySaved;
    public event Action FunctionAlreadyPresent;

    public void InvokeAddNewFunctionRequested(string function) => AddNewFunctionRequested?.Invoke(function);
    public void InvokeDeleteFunctionRequested() => DeleteFunctionRequested?.Invoke();
    public void InvokeSaveFunctionRequested() => SaveFunctionRequested?.Invoke();
    public void InvokeInvalidInputEntered(string explanation) => InvalidInputEntered?.Invoke(explanation);
    public void InvokeNewGraphSelected() => NewGraphSelected?.Invoke();
    public void InvokeGraphDeselected() => GraphDeselected?.Invoke();
    public void InvokeShowFunctionDetailsRequested() => ShowFunctionDetailsRequested?.Invoke();
    public void InvokeShowFunctionAnalysisRequested() => ShowFunctionAnalysisRequested?.Invoke();
    public void InvokeNewColorSelected(Color color) => NewColorSelected?.Invoke(color);
    public void InvokeCoordinateSystemSpawned(CoordinateSystem coordinateSystem) => CoordinateSystemSpawned?.Invoke(coordinateSystem);
    public void InvokeFunctionAlreadySaved() => FunctionAlreadySaved?.Invoke();
    public void InvokeFunctionAlreadyPresent() => FunctionAlreadyPresent?.Invoke();
}
