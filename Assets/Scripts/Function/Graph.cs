using System;
using UnityEngine;
using static UnityEngine.ParticleSystem;

[RequireComponent (typeof(ParticleSystem))]
public class Graph : MonoBehaviour
{
    public ParticleSystem _particleSystem;

    public Function _Function { get; private set; }
    private Color _baseColor;
    private float _minY;
    private float _maxY;
    private float _sizeDivider;
    private Particle[] _particles;
    private ParticleSystemRenderer _PSRenderer;

    private void Awake()
    {
        _particleSystem = GetComponent<ParticleSystem>();
        _PSRenderer = GetComponent<ParticleSystemRenderer>();
    }

    private void OnEnable()
    {
        //MainModule mainModule = _particleSystem.main;
        //mainModule.customSimulationSpace = transform.parent;
    }

    public void SetDataForVisuals(float minY, float maxY, Particle[] particles, float sizeDivider)
    {
        _minY = minY;
        _maxY = maxY;
        _sizeDivider = sizeDivider;
        _particles = particles;
    }

    public void SetFunction(Function function)
    {
        _Function = function;
    }

    public void SetColor(Color color)
    {
        _baseColor = color;
    }

    public string GetName()
    {
        return _Function.Name;
    }

    public Color GetCurrentColor()
    {
        return _baseColor;
    }

    public float GetCurrentOpacity()
    {
        return (float)Math.Round(_baseColor.a, 2);
    }

    public void Delete()
    {
        Destroy(gameObject);
    }

    public void ToggleVisibility(bool isVisible)
    {
        _PSRenderer.enabled = isVisible;
    }

    public void ChangeColor(Color color)
    {
        Color newColor = new Color(color.r, color.g, color.b, _baseColor.a);
        Color darkerColor = new Color(color.r * 0.5f, color.g * 0.5f, color.b * 0.5f, _baseColor.a);
        Color lighterColor = Color.Lerp(newColor, new Color(1f, 1f, 1f, _baseColor.a), 0.5f);

        for (int i = 0; i < _particles.Length; i++)
        {
            float t = Mathf.InverseLerp(_minY, _maxY, _particles[i].position.y / _sizeDivider);
            Color particleColor = Color.Lerp(darkerColor, lighterColor, t);
            _particles[i].startColor = particleColor;
        }

        _particleSystem.SetParticles(_particles);
    }

    public void ChangeOpacity(float value)
    {
        for (int i = 0; i < _particles.Length; i++)
        {
            Color currentColor = _particles[i].startColor;
            _particles[i].startColor = new Color(currentColor.r, currentColor.g, currentColor.b, value);
        }

        SetColor(new Color(_baseColor.r, _baseColor.g, _baseColor.b, value));
        //_baseColor.a = value;
        _particleSystem.SetParticles(_particles);
    }
}
