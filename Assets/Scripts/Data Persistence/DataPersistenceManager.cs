using System.Linq;
using UnityEngine;

public class DataPersistenceManager : MonoBehaviour
{
    [Header("File Storage Configs")]
    [SerializeField]
    private string _fileName;

    [SerializeField]
    private SavedFunctionsMenu _savedFunctionsMenu;

    private FileDataHandler _dataHandler;

    private SavedData _savedData;

    public static DataPersistenceManager Instance {  get; private set; }

    private void Awake()
    {
        if (Instance)
            Destroy(gameObject);
        else
            Instance = this;
    }

    private void Start()
    {
        _dataHandler = new FileDataHandler(Application.persistentDataPath, _fileName);
        LoadGame();
    }

    public void LoadGame()
    {
        _savedData = _dataHandler.Load();

        if (_savedData == null || _savedData.Functions.Count == 0)
        {
            _savedData = new SavedData();
            _savedFunctionsMenu.NoSavedData();
            Debug.Log("No saves or no function from the save list was chosen");
            return;
        }

        Function[] functions = new Function[_savedData.Functions.Count];
        Color[] colors = new Color[_savedData.Functions.Count];

        for (int i = 0; i < functions.Length; i++) 
        {
            SerializableGraphInfo graphInfo = _savedData.Functions[i];
            functions[i] = Function.ConvertFromGraphInfo(graphInfo);
            colors[i] = graphInfo.GraphColor;
        }

        _savedFunctionsMenu.LoadData(functions, colors);

        Debug.Log("Loaded " + functions.Length + " graphs");
    }

    public void SaveGraph(Graph graph)
    {
        string graphName = graph.GetName();
        if (_savedData.Functions.Any(f => f.Name == graphName))
        {
            EventSystem.Instance.InvokeFunctionAlreadySaved();
            return;
        }

        SerializableGraphInfo graphInfo = new SerializableGraphInfo();
        graphInfo.ConvertFromGraph(graph);

        Debug.Log("Saved " + graphInfo.Name + " with color " + graphInfo.GraphColor + " with a total of " + graphInfo.Points.Length + " points");
        _savedData.Functions.Add(graphInfo);
        _dataHandler.Save(_savedData);
    }

    public void DeleteGraph(int index)
    {
        _savedData.Functions.RemoveAt(index);
        _dataHandler.Save(_savedData);

        if (_savedData.Functions.Count == 0)
            _savedFunctionsMenu.NoSavedData();
    }
}
