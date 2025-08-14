using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    public float position = 0;
    public float speed = 0.01f;
    float bounderX = 8;
    public GameObject missile;
    public Sprite deathSprite;
    public Sprite playerSprite;
    public float destroyDelay = 0.3f;
    private int lives = 3;
    private GameLogicScript gameLogicScript;
    private bool live = true;
    public float cooldownTime = 0.5f;
    private bool canPress = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameLogicScript = FindFirstObjectByType<GameLogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (live)
        {
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                position -= speed;
                if (position < bounderX * -1)
                {
                    position += speed;
                }
                transform.position = new Vector2(position, transform.position.y);
            }
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                position += speed;
                if (position > bounderX)
                {
                    position -= speed;
                }
                transform.position = new Vector2(position, transform.position.y);
            }

            if (Input.GetKeyDown(KeyCode.Space) && canPress)
            {
                Instantiate(missile, new Vector2(transform.position.x, transform.position.y), Quaternion.identity);
                StartCoroutine(Cooldown());
            }
        }
    }

    IEnumerator Cooldown()
    {
        canPress = false;
        yield return new WaitForSeconds(cooldownTime);
        canPress = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyMissile"))
        {
            GetComponent<SpriteRenderer>().sprite = deathSprite;
            DeacreaseLives();
            //this.enabled = false;
        }
    }

    private void DeacreaseLives() {
        lives -= 1;
        live = false;
        gameLogicScript.UpdateLivesUI(lives);
        if (lives <= 0)
        {
            gameLogicScript.GameOver();
        } else
        {
            Invoke(nameof(ReBorn), 1f);
        }
    }

    private void ReBorn()
    {
        live = true;
        GetComponent<SpriteRenderer>().sprite = playerSprite;
    }
}
