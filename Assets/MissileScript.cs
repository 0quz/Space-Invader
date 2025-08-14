using System.Collections;
using UnityEngine;

public class MissileScript : MonoBehaviour
{
    public float speed = 5f;
    private GameLogicScript gameLogicScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameLogicScript = FindFirstObjectByType<GameLogicScript>();
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * speed;
        Destroy(gameObject, 5f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            int score = 0;
            if (collision.gameObject.name == "Enemy1(Clone)")
            {
                score += 10;
            }
            else if (collision.gameObject.name == "Enemy2(Clone)")
            {
                score += 20;
            }
            else if (collision.gameObject.name == "Enemy3(Clone)")
            {
                score += 40;
            }
            else
            {
                score += 100;
            }
            if (collision.gameObject.GetComponent<EnemyScript>().enabled)
            {
                gameLogicScript.AddScore(score);
                Destroy(gameObject);
            }
        }
        if (collision.CompareTag("Shelter"))
        {
            Destroy(gameObject);
        }
    }
}
