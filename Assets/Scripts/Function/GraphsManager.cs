using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GraphsManager : MonoBehaviour
{
    [SerializeField]
    private InputManager _inputManager;

    [SerializeField]
    private SelectionSystem _selectionSystem;

    private Dictionary<Graph, FunctionInfoUI> _currentGraphsToFunctionInfo;

    private void Awake()
    {
        _currentGraphsToFunctionInfo = new Dictionary<Graph, FunctionInfoUI>();

        EventSystem.Instance.DeleteFunctionRequested += DeleteGraph;
        EventSystem.Instance.NewColorSelected += ChangeColor;
    }

    private void OnDestroy()
    {
        EventSystem.Instance.DeleteFunctionRequested -= DeleteGraph;
        EventSystem.Instance.NewColorSelected -= ChangeColor;
    }

    public bool IsPresentInTheScene(string function)
    {
        if (_currentGraphsToFunctionInfo.Keys.Any(key => key.GetName() == function))
            return true;
        return false;
    }

    public Graph FunctionInfoUIToGraph(FunctionInfoUI functionInfoUI)
    {
        Graph graph = _currentGraphsToFunctionInfo.FirstOrDefault(x => x.Value == functionInfoUI).Key;
        return graph;
    }

    public void AddGraph(Graph graph)
    {
        _selectionSystem.CurrentSelected = graph;
        FunctionInfoUI functionInfoUI = _inputManager.AddNewFunctionInfo();
        _currentGraphsToFunctionInfo.Add(graph, functionInfoUI);
    }

    public void DeleteGraph()
    {
        Graph graph = _selectionSystem.CurrentSelected;
        if (graph != null)
        {
            FunctionInfoUI functionInfoUI = _currentGraphsToFunctionInfo[graph];
            if (functionInfoUI != null)
                Destroy(functionInfoUI.gameObject);

            _currentGraphsToFunctionInfo.Remove(graph);
            graph.Delete();
        }
    }

    public void ChangeVisibility(FunctionInfoUI functionInfoUI, bool isVisible)
    {
        Graph graph = _currentGraphsToFunctionInfo.FirstOrDefault(x => x.Value == functionInfoUI).Key;
        if (graph != null)
            graph.ToggleVisibility(isVisible);
    }

    public void SetColorPicker()
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            Color originalColor = currentGraph.GetCurrentColor();
            ColorPicker.Create(originalColor, "", currentGraph.ChangeColor, EventSystem.Instance.InvokeNewColorSelected);
        }
    }

    public void ChangeTransparency(float value)
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        currentGraph.ChangeOpacity(value);
    }

    public void ChangeColor(Color color)
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        currentGraph.SetColor(color);

        FunctionInfoUI functionInfoUI = _currentGraphsToFunctionInfo[currentGraph];
        if (functionInfoUI != null)
        {
            functionInfoUI.SetData();
        }
    }
}
