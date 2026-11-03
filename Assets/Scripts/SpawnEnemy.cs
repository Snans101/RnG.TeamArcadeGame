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
        enemyCount = 25;
        for (int i = 0; i < enemyCount; i++)
        {
            EnemySpawn();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyCount == 25)
        {
            waveCount++;
            enemyCount = 0;
        }
    }
    void EnemySpawn()
    {
        float randomX = Random.Range(boundX * -1, boundX);
        float randomY = Random.Range(boundY * -1, boundY);
        Vector2 randomPosition = new Vector2(randomX, randomY);
        Instantiate(enemy, randomPosition, Quaternion.identity);
    }

}
