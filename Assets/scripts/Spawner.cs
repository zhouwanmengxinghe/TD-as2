using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<Wave> waves; // Wave definitions to spawn
    public Transform startPoint; // Spawn origin for enemies
    public static Spawner instance{get; private set;}
    private int enemynumber = 0; 
    private void Awake(){
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnWaves(){
        int waveIndex = 0;
        foreach (Wave wave in waves){
            waveIndex++;
            if(build.Instance != null){
                build.Instance.SetWave(waveIndex, waves.Count);
            }
            // Spawn enemies for this wave at defined rate
            for (int i = 0; i < wave.count; i++){
                Instantiate(wave.enemyPrefab, startPoint.position, startPoint.rotation);
                enemynumber++;
                yield return new WaitForSeconds(wave.rate);
            }
            // Wait until all enemies are destroyed before next wave
            while (enemynumber>0){
                yield return null;
            }
        }
        yield return null;
    }
    public void deleteenmy(){
        // Called by enemy when it dies or reaches end
        if(enemynumber>0){
            enemynumber--;
        }
    }
}
