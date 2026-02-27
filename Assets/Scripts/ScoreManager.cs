using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int score = 0;
    public int targetScore = 10;

    public TextMeshProUGUI scoreText;

    void Awake()
    {
        Debug.Log("ScoreManager Awake: " + gameObject.name);

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        Debug.Log("AddScore CALLED with: " + amount);

        score += amount;
        UpdateUI();

        if (score >= targetScore)
        {
            OnTargetReached();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = score + " / " + targetScore;
    }

    void OnTargetReached()
    {
        Debug.Log("Target score reached!");
        // later: unlock exit / show message / load next level
    }

    public bool HasReachedTarget()
    {
        return score >= targetScore;
    }
}
