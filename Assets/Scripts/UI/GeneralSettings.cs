using UnityEngine;

public class GeneralSettings : MonoBehaviour
{
    [SerializeField]
    private ToggleSwitch _dividersSwitch;

    [SerializeField]
    private ToggleSwitch _axisSwitch;

    public CoordinateSystem _coordinateSystem;

    private void Start()
    {
        EventSystem.Instance.CoordinateSystemSpawned += ConfigureCoordinateSystem;
    }

    private void OnDestroy()
    {
        EventSystem.Instance.CoordinateSystemSpawned -= ConfigureCoordinateSystem;
    }

    private void ConfigureCoordinateSystem(CoordinateSystem coordinateSystem)
    {
        _coordinateSystem = coordinateSystem;

        coordinateSystem.ToggleDividers(_dividersSwitch.CurrentValue);
        coordinateSystem.ToggleAxis(_axisSwitch.CurrentValue);
    }

    public void DividersSwitched()
    {
        if (_coordinateSystem == null)
            _coordinateSystem = FindObjectOfType<CoordinateSystem>();

        if (_coordinateSystem == null)
            return;

        _coordinateSystem.ToggleDividers(_dividersSwitch.CurrentValue);
    }

    public void AxisSwitched()
    {
        if (_coordinateSystem == null)
            _coordinateSystem = FindObjectOfType<CoordinateSystem>();

        if (_coordinateSystem == null) return;

            _coordinateSystem.ToggleAxis(_axisSwitch.CurrentValue);
    }

    public void DeleteCoordinateSystem()
    {
        if (_coordinateSystem == null)
            _coordinateSystem = FindObjectOfType<CoordinateSystem>();

        if (_coordinateSystem == null) return;

            _coordinateSystem.Delete();
    }
}
