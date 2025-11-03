using UnityEngine;
using UnityEngine.UI;

public class enemy : MonoBehaviour
{
    
    private int point = 0;
    private Vector3 target = Vector3.zero;
    public float speed = 4;
    public float heightOffset = 0f;
    public float maxHealth = 100f; 
    private float currentHealth;
    public Slider flood;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize health and first waypoint target
        currentHealth = maxHealth; 
        Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
        target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
        // Cache health bar slider and sync value
        flood = transform.Find("Canvas/flood").GetComponent<Slider>();
        flood.value = currentHealth / maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (point < wayroad.instance.GetWaypointCount())
        {
            // Move towards current waypoint target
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
    
   
    public void TakeDamage(float damage)
    {
        // Apply damage and update health bar
        currentHealth -= damage;
        flood.value = currentHealth / maxHealth;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    
    private void Die()
    {
        // Grant kill reward and cleanup
        if(build.Instance != null){
            build.Instance.add(build.Instance.killReward);
        }
        Spawner.instance.deleteenmy(); 
        Destroy(gameObject); 
    }
}
