using UnityEngine;

public class SaveLoadSystem : MonoBehaviour
{
    [SerializeField]
    private SelectionSystem _selectionSystem;

    private void Start()
    {
        EventSystem.Instance.SaveFunctionRequested += SaveGraph;
    }

    private void OnDestroy()
    {
        EventSystem.Instance.SaveFunctionRequested -= SaveGraph;
    }

    private void SaveGraph()
    {
        Graph currentGraph = _selectionSystem.CurrentSelected;
        if (currentGraph != null)
        {
            DataPersistenceManager.Instance.SaveGraph(currentGraph);
        }
    }
}
