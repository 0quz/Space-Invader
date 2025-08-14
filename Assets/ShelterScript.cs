using UnityEngine;

public class ShelterScript : MonoBehaviour
{
    public int durabilityt = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyMissile"))
        {
            durabilityt -= 1;
            if (durabilityt < 1)
            {
                Destroy(gameObject);
            }
        }
    }
}
