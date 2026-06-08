using UnityEngine;

public class ExplosionFX_Messy : MonoBehaviour
{
    public float duration = 1.5f;
    private float timer;

    private void OnEnable()
    {
        timer = duration;

        // drop particle redo
        ParticleSystem ps = GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Clear();
            ps.Play();
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            // pool it brh
            GameController_Messy.instance.FactoryReturnExplosion(gameObject);
        }
    }
}