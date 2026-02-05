using System;
using UnityEngine;

[Serializable]
public class SerializableGraphInfo
{
    public string Name;
    public Color GraphColor;
    public Vector3[] Points;

    public SerializableGraphInfo()
    {
        Name = "";
        GraphColor = default;
        Points = null;
    }

    public void ConvertFromGraph(Graph graph)
    {
        Name = graph.GetName();
        Points = graph._Function.Points.ToArray();
        GraphColor = graph.GetCurrentColor();
    }
}
