using UnityEngine;

public class PooledEffect : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float lifetime = 1.5f;

    private ObjectPool pool;
    private Vector3 baseScale;
    private float timer;

    private void Awake()
    {
        pool = GetComponentInParent<ObjectPool>();
        baseScale = transform.localScale;
    }

    public void Play(float intensity)
    {
        transform.localScale = baseScale * intensity;
        timer = lifetime;
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
            pool.Release(gameObject);
    }
}
