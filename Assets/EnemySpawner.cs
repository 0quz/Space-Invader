using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemy1;
    public GameObject enemy2;
    public GameObject enemy3;
    public GameObject bonusEnemy;
    float timer = 0;
    float speed = 0.5f;
    float direction = 1;
    float prevDirection = 1;
    GameLogicScript gameLogicScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameLogicScript = FindFirstObjectByType<GameLogicScript>();
        StartCoroutine(BonusEnemySpawnRoutine());
        for (int i = 0; i < 2; i++)
        {
            for (int j = -5; j < 5; j++)
            {
                Instantiate(enemy1, new Vector2(j, i), Quaternion.identity, transform);
            }
        }
        for (int i = 2; i < 4; i++)
        {
            for (int j = -5; j < 5; j++)
            {
                Instantiate(enemy2, new Vector2(j, i), Quaternion.identity, transform);
            }
        }
        for (int i = -5; i < 5; i++)
        {
            Instantiate(enemy3, new Vector2(i, 4), Quaternion.identity, transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 1)
        {
            if (prevDirection != direction)
            {
                transform.position = new Vector2(transform.position.x, transform.position.y - speed);
            } else
            {
                transform.position = new Vector2(transform.position.x + speed * direction, transform.position.y);
            }
            if (transform.position.x >= 4)
            {
                prevDirection = direction;
                direction = -1;
            }
            else if (transform.position.x <= -3)
            {
                prevDirection = direction;
                direction = 1;
            }
            timer = 0;
        }

        if (transform.childCount <= 0)
        {
            gameLogicScript.GameOver();
        }
    }

    IEnumerator BonusEnemySpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(12, 25);
            yield return new WaitForSeconds(waitTime);
            if (waitTime % 2 == 0)
            {
                Instantiate(bonusEnemy, new Vector2(10, 4.6f), bonusEnemy.transform.rotation);
            } else
            {
                Instantiate(bonusEnemy, new Vector2(-10, 4.6f), bonusEnemy.transform.rotation);
            }
        }
    }
}
