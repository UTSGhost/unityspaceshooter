using System;
using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField]
    private GameObject Astroid;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(spawnEnemy());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator spawnEnemy()
    {
        while(true){
        var position = new Vector3(UnityEngine.Random.Range(-13.0f, 13.0f), transform.position.y, transform.position.z);
        Instantiate(Astroid,position,Quaternion.identity);
        yield return new WaitForSeconds(1f);
        }
    }
}
