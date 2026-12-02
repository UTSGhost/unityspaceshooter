using System;
using System.Security.Cryptography;
using Unity.Mathematics;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float speed = 500.0f;

    // Update is called once per frame
    void Update()
    {
        float amountToMove = 0.01f * speed;
        transform.Translate(-1 * Vector3.up * amountToMove * Time.deltaTime, Space.World);

        if (transform.position.y < -4.4)
        {
            Reset();
        }
    }

    public void Reset()
    {
        transform.position =  new Vector3(transform.position.x, 14, transform.position.z);
    }
}
