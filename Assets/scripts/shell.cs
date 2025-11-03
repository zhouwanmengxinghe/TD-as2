using UnityEngine;

public class shell : MonoBehaviour
{
    // Homing projectile that damages its target
    public Transform target; 
    public float speed = 10f; 
    public float damage = 50f; 
    public GameObject explosionEffect; // Optional impact effect
    public Vector3 forwardOffset = Vector3.zero; 
    
    private void Update()
    {
        
        if (target == null)
        {
            
            Destroy(gameObject);
            return;
        }
        
        // Move towards target
        Vector3 direction = (target.position - transform.position).normalized;
        
        // Update position and rotation facing target
        transform.position += direction * speed * Time.deltaTime;
        
        
     
        if (direction != Vector3.zero)
        {
            
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            
            
            if (forwardOffset != Vector3.zero)
            {
                targetRotation *= Quaternion.Euler(forwardOffset);
            }
           
            transform.rotation = targetRotation;
        }
        
        
        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        if (distanceToTarget < 1f)
        {
           
            HitTarget(); 
        }
    }
    
   
    private void HitTarget()
    {
       
        enemy enemyScript = target.GetComponent<enemy>();
        if (enemyScript != null)
        {
            // Apply damage to the enemy
            enemyScript.TakeDamage(damage);
        }
        
      
        if (explosionEffect != null)
        {
            GameObject explosion = Instantiate(explosionEffect, transform.position, transform.rotation);
           
            ParticleSystem ps = explosion.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                
                Destroy(explosion, ps.main.duration);
            }
           
        }
        
       
        // Destroy projectile after impact
        Destroy(gameObject);
    }
    
    
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.transform == target)
        {
            // Ensure damage is applied when collider hits target
            HitTarget(); 
        }
    }
}