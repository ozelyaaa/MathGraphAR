using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.AR;

public class CoordinateSystem : MonoBehaviour
{
    [SerializeField]
    private GameObject[] _dividers;

    [SerializeField]
    private GameObject _visuals;

    [SerializeField]
    private Transform _graphHolderParent;

    private GraphGenerator _graphGenerator;
    private ARPlacementInteractable _arPlacementInteractable;

    private void Start()
    {
        Debug.Log(this);
        EventSystem.Instance.InvokeCoordinateSystemSpawned(this);
        _graphGenerator = FindObjectOfType<GraphGenerator>();
        _arPlacementInteractable = GameObject.FindGameObjectWithTag("ARPlacementInteractable").GetComponent<ARPlacementInteractable>();
        MoveGraphHolderIn();
    }

    public void Delete()
    {
        Transform graphHolder = _graphGenerator.GraphHolder;

        graphHolder.SetParent(null);
        graphHolder.position = Vector3.zero;
        graphHolder.localScale = Vector3.one;
        graphHolder.rotation = Quaternion.identity;
        foreach (ParticleSystemRenderer ps in graphHolder.GetComponentsInChildren<ParticleSystemRenderer>())
        {
            ps.enabled = false;
        }

        if(_arPlacementInteractable != null)
            _arPlacementInteractable.enabled = true;

        Destroy(gameObject);
    }

    private void MoveGraphHolderIn()
    {
        if (_graphGenerator == null)
            return;
        _graphGenerator.GraphHolder.gameObject.SetActive(true);
        _graphGenerator.GraphHolder.SetParent(_graphHolderParent);
        _graphGenerator.GraphHolder.localPosition = Vector3.zero;

        foreach (ParticleSystemRenderer ps in _graphGenerator.GraphHolder.GetComponentsInChildren<ParticleSystemRenderer>())
        {
            ps.enabled = true;
        }
    }

    public void ToggleDividers(bool isOn)
    {
        foreach (var item in _dividers)
        {
            item.SetActive(isOn);
        }
    }

    public void ToggleAxis(bool isOn) 
    {  
        _visuals.SetActive(isOn);
    }
}
