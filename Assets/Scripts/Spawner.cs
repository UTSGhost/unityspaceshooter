using System;
using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField]
    private GameObject Astroid;
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private float spawnInterval = 1f;
    private WaitForSeconds interval;

    private Vector3 screenPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        screenPos = mainCamera.WorldToViewportPoint(transform.position);
        interval = new WaitForSeconds(spawnInterval);
        StartCoroutine(spawnEnemy());
    }

    IEnumerator spawnEnemy()
    {
        while(true){
        var position = mainCamera.ViewportToWorldPoint(new Vector3(UnityEngine.Random.Range(0.05f, 0.95f),screenPos.y,screenPos.z));
        Instantiate(Astroid,position,Quaternion.identity);
        yield return interval;
        }
    }
}
