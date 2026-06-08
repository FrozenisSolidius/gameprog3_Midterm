using UnityEngine;

public class EnemySpawner_Messy : MonoBehaviour
{
    public float spawnInterval = 2f;
    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Vector3 randomPosition = new Vector3(Random.Range(-10f, 10f), 0f, Random.Range(-10f, 10f));

            GameController_Messy.instance.FactorySpawnEnemy(randomPosition, Quaternion.identity);
        }
    }
}