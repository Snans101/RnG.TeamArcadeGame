using UnityEngine;

public class EnemyHealthTracker : MonoBehaviour
{
    public int EnemyH = 20; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (EnemyH == 0)
        {
            Destroy(gameObject);
        }
    }
}
