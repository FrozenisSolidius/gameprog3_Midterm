using UnityEngine;

public class EnemyPrefabScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    private void Update()
    {
        if (!GameController_Messy.instance.IsInPlayingState())
        {
            return;
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Vector3 direction = (player.transform.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
            transform.LookAt(player.transform);

            // dist check i dont wanna borther with collision
            if (Vector3.Distance(transform.position, player.transform.position) < 1.5f)
            {
                GameController_Messy.instance.EnemyReachedPlayer();

                //back to the pool u go
                GameController_Messy.instance.FactoryReturnEnemy(gameObject);
            }
        }
    }

    public void DieByBullet()
    {
        // drop an explosion
        GameController_Messy.instance.FactorySpawnExplosion(transform.position);
        GameController_Messy.instance.FactoryReturnEnemy(gameObject);
    }
}