using System;
using System.Collections.Generic;

[Serializable]
public class SavedData
{
    public List<SerializableGraphInfo> Functions;

    public SavedData()
    {
        Functions = new();
    }
}
