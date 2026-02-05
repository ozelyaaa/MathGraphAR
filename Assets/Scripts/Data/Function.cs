using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Function
{
    public string Name { get; private set; }
    public List<Vector3> Points { get; private set; }
    //public bool _is3D { get; private set; }

    public Function()
    {
        Name = "";
        Points = new List<Vector3>();
    }

    public Function(string name, List<Vector3> points)
    {
        Name = name;
        Points = points;
    }

    public static Function ConvertFromGraphInfo(SerializableGraphInfo graphInfo)
    {
        Function function = new Function();

        function.Name = graphInfo.Name;
        foreach (var point in graphInfo.Points)
        {
            function.Points.Add(new Vector3(point[0], point[1], point[2]));
        }

        return function;
    }
}
