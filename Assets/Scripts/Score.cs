using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score Instance { get; private set; }

    [SerializeField] private TMP_Text label;
    private int score = 0;

    void OnEnable()
    {
        Projectile.OnEnemyHit += IncreaseScore;
    }
    void OnDisable()
    {
        Projectile.OnEnemyHit -= IncreaseScore;
    }
    private void Awake()
    {
        // Set up the Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UpdateLabel();
    }

    public void IncreaseScore()
    {
        score++;
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        label.text = $"Score: {score}";
    }
}