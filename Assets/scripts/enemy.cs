using UnityEngine;

public class enemy : MonoBehaviour
{
    private int point = 0;
    private Vector3 target = Vector3.zero;
    public float speed = 4;
    public float heightOffset = 0f; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
        target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (point < wayroad.instance.GetWaypointCount())
        {
            transform.Translate((target - transform.position).normalized * speed * Time.deltaTime, Space.World);
            if (Vector3.Distance(transform.position, target) < 0.1f)
            {
                point++;
                if (point < wayroad.instance.GetWaypointCount())
                {
                    Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
                    target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
                }
                else
                {
                    Destroy(gameObject); 
                    Spawner.instance.deleteenmy();
                }
            }
        }
    }
}
