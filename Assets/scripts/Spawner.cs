using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<Wave> waves;
    public Transform startPoint;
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
        foreach (Wave wave in waves){
            for (int i = 0; i < wave.count; i++){
                Instantiate(wave.enemyPrefab, startPoint.position, startPoint.rotation);
                enemynumber++;
                yield return new WaitForSeconds(wave.rate);
            }
            while (enemynumber>0){
                yield return null;
            }
        }
        yield return null;
    }
    public void deleteenmy(){
        if(enemynumber>0){
            enemynumber--;
        }
    }
}
