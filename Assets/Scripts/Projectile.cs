using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10.0f;
    public Score score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    // Update is called once per frame
    void Update()
    {
        float amountToMove = 0.01f * speed;
        transform.Translate(Vector3.up * amountToMove * Time.deltaTime, Space.Self);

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
            other.gameObject.GetComponent<Enemy>().Reset();
            score.increaseScore();
            Destroy(this.gameObject);
        }
    }
}
