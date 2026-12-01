using System;
using System.Security.Cryptography;
using Unity.Mathematics;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 500.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float amountToMove = 0.01f * speed;
        transform.Translate(-1 * Vector3.up * amountToMove * Time.deltaTime, Space.World);

        if (transform.position.y < -4.4)
        {
            //this.gameObject.SetActive(false);
            //Destroy(gameObject);
            Reset();
        }
    }

    public void Reset()
    {
        float something = UnityEngine.Random.Range(-1.0f, 1.0f);
        transform.position =  new Vector3(transform.position.x, 14, transform.position.z);
    }
}
