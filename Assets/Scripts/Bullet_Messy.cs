using UnityEngine;

public class BulletPrefabScript : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 2f;
    private float timer;

    private void OnEnable()
    {
        timer = lifetime;
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed;
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            GameController_Messy.instance.FactoryReturnBullet(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyPrefabScript enemy = other.GetComponent<EnemyPrefabScript>();
            if (enemy != null)
            {
                enemy.DieByBullet();
            }

            GameController_Messy.instance.FactoryReturnBullet(gameObject);
        }
    }
}