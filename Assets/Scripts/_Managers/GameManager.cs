using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int score = 0;
    public int enemyNumber = 0;
    private bool levelEnd;

    public Animator[] doorAnimator;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        levelEnd = false;
    }

    public void AddEnemy()
    {
        enemyNumber++;
    }

    public void ReduceEnemy()
    {
        enemyNumber--;
    }

    public void AddScore(int value)
    {
        score += value;
        Debug.Log("Score: " + score);
    }

    private void LateUpdate()
    {
        if (doorAnimator == null) return;

        if (enemyNumber <= 0)
        {
            levelEnd = true;
            for (int i = 0; i < doorAnimator.Length; i++)
            {
                doorAnimator[i].SetBool("Open", true);

            }
        }
    }

}