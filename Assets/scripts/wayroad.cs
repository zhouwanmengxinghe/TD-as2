using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class wayroad : MonoBehaviour
{
   public static wayroad instance{get; private set;}
    private void Awake()
    {
       
       instance = this;
       Init();
    }
    [SerializeField] private List<Transform> waypoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Init()
    {
        Transform[] transforms = transform.GetComponentsInChildren<Transform>();
        waypoints = new List<Transform>(transforms);
        waypoints.RemoveAt(0);
    }
    public int GetWaypointCount()
    {
        return waypoints.Count;
    }
    public Vector3 GetWaypointPosition(int index)
    {
        return waypoints[index].position;
    }

}
