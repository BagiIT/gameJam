using UnityEngine;
using System.Collections.Generic;
public class PathManager : MonoBehaviour
{
    public List<Path> paths = new List<Path>();

    private Dictionary<int, Path> pathLookup;

    void Start()
    {
        pathLookup = new Dictionary<int, Path>();

        foreach (var path in paths)
        {
            pathLookup[path.pathId] = path;
        }
    }

    public Path GetPath(int id)
    {
        return pathLookup[id];
    }
    
    public Transform GetSpawnPoint(int id)
    {
        return pathLookup[id].transform;
    }
}
