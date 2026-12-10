using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //public Transform[] points;
    public List<Transform> points = new();
    void Start()
    {
        // GameObject spg = GameObject.Find("SpawnPointGroup");
        // if (spg != null)
        // {
        //     Transform spawnPointGroup = spg.GetComponent<Transform>();
        //     if (spawnPointGroup != null)
        //     {
        //         points = spawnPointGroup.GetComponentsInChildren<Transform>();
        //     }
        // }
        Transform spawnPointGroup = GameObject.Find("SpawnPointGroup")?.transform;
        //points = spawnPointGroup?.GetComponentsInChildren<Transform>();
        //spawnPointGroup?.GetComponentsInChildren(points);
        foreach (Transform point in spawnPointGroup)
        {
            points.Add(point);
        }
    }

    void Update()
    {
        
    }
}
