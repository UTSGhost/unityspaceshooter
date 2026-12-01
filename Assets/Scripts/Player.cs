using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class Player : MonoBehaviour
{
    public float speed = 1500.0f;
    public int lives = 3;
    public bool invulnerable = false;

    [SerializeField]
    private GameObject Projectile;
    [SerializeField]
    private Transform leftWeaponPosition;
    [SerializeField]
    private Transform rightWeaponPosition;
    [SerializeField]
    private Camera camera;
    [SerializeField]
    private Transform leftBorder;
    [SerializeField]
    private Transform rightBorder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //SceneManager.LoadScene("MainScene");
    }

    IEnumerator hitByEnemy()
    {
        invulnerable = true;
        
        lives--;
        Debug.Log("Took dmg, lives remaining: " + lives);
        if (lives < 1)
        {
            Debug.Log("u died");
            SceneManager.LoadScene("GameOverScene");
        }
        for(int i = 0; i<4; i++)
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) {r.material.color = Color.red;}
            yield return new WaitForSeconds(0.25f);
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) {r.material.color = Color.white;}
            yield return new WaitForSeconds(0.25f);
        }
        invulnerable = false;
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position += Vector3.right * 0.01f;
        float amountToMove = 0.01f * speed * InputSystem.actions.FindAction("Move").ReadValue<Vector2>().x;
        transform.Translate(Vector3.right * amountToMove * Time.deltaTime, Space.World);


        if(Projectile != null && Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(Projectile, leftWeaponPosition.position, Quaternion.identity);
            Instantiate(Projectile, rightWeaponPosition.position, Quaternion.identity);
        }
        Vector3 screenPosLeft = camera.WorldToViewportPoint(leftBorder.transform.position);
        Vector3 screenPosRight = camera.WorldToViewportPoint(rightBorder.transform.position);
        Vector3 screenPos = camera.WorldToViewportPoint(transform.position);
        

        if(screenPosLeft.x > 1.1f)
        {
            transform.position = camera.ViewportToWorldPoint(new Vector3(0,screenPos.y,screenPos.z));
        }
        if(screenPosRight.x < -0.1f)
        {
            transform.position = camera.ViewportToWorldPoint(new Vector3(1f,screenPos.y,screenPos.z));
        }
        //Debug.Log("current screenpos x:" + screenPos.x);
        //Debug.Log("current screenposleft x:" + screenPosLeft.x);
        //Debug.Log("current screenposright x:" + screenPosRight.x);
    }

    private void OnTriggerEnter(Collider other)
    {
        //if (other.gameObject.tag == "Astroid")
        
        Enemy enemy;
        if (other.gameObject.TryGetComponent<Enemy>(out enemy))
        {
            Debug.Log("Hit by enemy");
            other.gameObject.GetComponent<Enemy>().Reset();
            if(invulnerable){return;}
            StartCoroutine(hitByEnemy());
        }
    }

    
}
