using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemy;
    public float boundX = 15;
    public float boundY = 15;
    public float enemyCount = 25;
    public float waveCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.childCount == 0)
        {
            enemyCount = 25;
            for (int i = 0; i < enemyCount; i++)
            {
                EnemySpawn();
                
            }
            waveCount++;
        }
    }
    void EnemySpawn()
    {
        float randomX = Random.Range(boundX * -1, boundX);
        float randomY = Random.Range(boundY * -1, boundY);
        Vector2 randomPosition = new Vector2(randomX, randomY);
        Instantiate(enemy, randomPosition, Quaternion.identity, transform);
    }
    void MiniBossSpawn()
    {

    }

}
