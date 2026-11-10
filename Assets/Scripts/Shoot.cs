using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    public InputAction fire;
    private bool enemyHere = false;
    public GameObject playerSprite;
    public GameObject playerSprite2;
    public EnemyHealthTracker enemyHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fire.Enable();
        playerSprite = GameObject.Find("Player 1");
        playerSprite2 = GameObject.Find("Player 2"); 
    }

    // Update is called once per frame
    void Update()
    {
        if (fire.WasPressedThisFrame() && enemyHere == true)
        {
            enemyHealth.EnemyH -= 5;
            Debug.Log("I fired gun");
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
        {
            enemyHealth = collision.GetComponent<EnemyHealthTracker>();
            enemyHere = true;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
        {
            enemyHealth = collision.GetComponent<EnemyHealthTracker>();
            enemyHere = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Enemy")
        {
            enemyHere = false;
        }
    }
}
