using UnityEngine;

public class EnemyHealthTracker : MonoBehaviour
{
    
    public int EnemyHMax = 20;
    public float EnemyH;
    public int damageEnemy = 2;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemyH = EnemyHMax;
    }

    // Update is called once per frame
    void Update()
    {
        if (EnemyH < 1)
        {
            Destroy(gameObject);
        }
    }

    
}
