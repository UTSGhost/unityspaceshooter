using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float speed = 1.0f;
    public static event Action OnEnemyHit;

    // Update is called once per frame
    void Update()
    {

        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.Self);

        if (transform.position.y > 20)
        {
            //this.gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //if (other.gameObject.tag == "Astroid")
        Enemy enemy;
        if (other.gameObject.TryGetComponent<Enemy>(out enemy))
        {
            Debug.Log("Hitting by some enemy");
            enemy.Reset();
            OnEnemyHit?.Invoke();
            Destroy(this.gameObject);
        }
    }
}
