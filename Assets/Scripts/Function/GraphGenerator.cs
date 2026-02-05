using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class GraphGenerator : MonoBehaviour
{
    public Transform GraphHolder;

    [SerializeField]
    private GraphsManager _graphsManager;

    [SerializeField]
    private Graph _graphPrefab;
     
    [SerializeField]
    private float _particleSize = 0.5f;

    [SerializeField]
    private float _sizeMultiplier = 0.1f;

    public void SetGraphParent(Transform graphParent)
    {
        GraphHolder = graphParent;
    }

    //with random color (when generated first time)
    public void Generate(Function function)
    {
        Graph newGraph = Instantiate(_graphPrefab, GraphHolder);
        newGraph.SetFunction(function);

        Particle[] particles = ConfigureParticles(function.Points, newGraph);
        ParticleSystem particleSystem = newGraph.GetComponent<ParticleSystem>();

        particleSystem.SetParticles(particles, particles.Length);
        particleSystem.transform.localPosition = Vector3.zero;

        _graphsManager.AddGraph(newGraph);
    }

    //with predefined color (when loaded)
    public void Generate(Function function, Color color)
    {
        Graph newGraph = Instantiate(_graphPrefab, GraphHolder);
        newGraph.SetFunction(function);

        Particle[] particles = ConfigureParticles(function.Points, newGraph, color);
        ParticleSystem particleSystem = newGraph.GetComponent<ParticleSystem>();

        particleSystem.SetParticles(particles, particles.Length);
        particleSystem.transform.localPosition = Vector3.zero;

        _graphsManager.AddGraph(newGraph);
    }

    private Particle[] ConfigureParticles(List<Vector3> points, Graph graph)
    {
        Particle[] particles = new Particle[points.Count];
        Color baseColor = new Color
        (
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            1f
        );

        graph.SetColor(baseColor);

        Color darkerColor = new Color(baseColor.r * 0.5f, baseColor.g * 0.5f, baseColor.b * 0.5f, baseColor.a);
        Color lighterColor = Color.Lerp(baseColor, Color.white, 0.5f);

        float minY = float.MaxValue;
        float maxY = float.MinValue; 

        for (int i = 0; i < points.Count; i++)
        {
            if (points[i].y < minY) minY = points[i].y;
            if (points[i].y > maxY) maxY = points[i].y;
        }

        for (int i = 0; i < particles.Length; i++)
        {
            float t = Mathf.InverseLerp(minY, maxY, points[i].y);
            Color particleColor = Color.Lerp(darkerColor, lighterColor, t);

            particles[i].position = points[i] * _sizeMultiplier;
            particles[i].startSize = _particleSize;
            particles[i].startColor = particleColor;
        }

        graph.SetDataForVisuals(minY, maxY, particles, _sizeMultiplier);
        return particles;
    }

    private Particle[] ConfigureParticles(List<Vector3> points, Graph graph, Color color)
    {
        Particle[] particles = new Particle[points.Count];
        Color baseColor = color;

        graph.SetColor(baseColor);

        Color darkerColor = new Color(baseColor.r * 0.5f, baseColor.g * 0.5f, baseColor.b * 0.5f, baseColor.a);
        Color lighterColor = Color.Lerp(baseColor, Color.white, 0.5f);

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        for (int i = 0; i < points.Count; i++)
        {
            if (points[i].y < minY) minY = points[i].y;
            if (points[i].y > maxY) maxY = points[i].y;
        }

        for (int i = 0; i < particles.Length; i++)
        {
            float t = Mathf.InverseLerp(minY, maxY, points[i].y);
            Color particleColor = Color.Lerp(darkerColor, lighterColor, t);

            particles[i].position = points[i] * _sizeMultiplier;
            particles[i].startSize = _particleSize;
            particles[i].startColor = particleColor;
        }

        graph.SetDataForVisuals(minY, maxY, particles, _sizeMultiplier);
        return particles;
    }

    public bool AddGraph(Function function, Color color)
    {
        if (_graphsManager.IsPresentInTheScene(function.Name))
            return false;

        Generate(function, color);
        return true;
    }
}
