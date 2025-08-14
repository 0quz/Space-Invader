using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

public enum EnemyType
{
    Enemy1,
    Enemy2,
    Enemy3,
    BonusEnemy
}

public class EnemyScript : MonoBehaviour
{
    public EnemyType enemyType;
    public GameObject enemyMissile;
    public GameObject bonusEnemy;
    public float bonusEnemySpeed = 6f;
    public float destroyDelay = 0.3f;
    public Animator animator;
    public Sprite deathSprite;
    private Rigidbody2D bonusEnemyRb;
    private GameLogicScript gameLogicScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameLogicScript = FindFirstObjectByType<GameLogicScript>();
        switch (enemyType)
        {
            case EnemyType.Enemy1:
                break;
            case EnemyType.Enemy2:
                break;
            case EnemyType.Enemy3:
                StartCoroutine(MissileLunchRoutine());
                break;
            case EnemyType.BonusEnemy:
                bonusEnemyRb = GetComponent<Rigidbody2D>();
                if (gameObject.transform.position.x > 0)
                {
                    bonusEnemyRb.linearVelocity = Vector2.left * bonusEnemySpeed;
                } else
                {
                    bonusEnemyRb.linearVelocity = Vector2.right * bonusEnemySpeed;
                }
                Destroy(gameObject, 7f);
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < -3)
        {
            gameLogicScript.GameOver();
        }
    }

    IEnumerator MissileLunchRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(10f, 20f);
            yield return new WaitForSeconds(waitTime);

            Instantiate(enemyMissile, transform.position, enemyMissile.transform.rotation);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Missile"))
        {
            if (animator)
            {
                animator.enabled = false;
            } else
            {
                GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            }
            GetComponent<SpriteRenderer>().sprite = deathSprite;
            this.enabled = false;
            Destroy(gameObject, destroyDelay);
        }
    }
}

