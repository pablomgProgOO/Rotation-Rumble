using UnityEngine;

// ImpactSparks  : effet « Electrical sparks » au contact de deux toupies
public class BattlePools : MonoBehaviour
{
    [SerializeField] private ObjectPool impactSparks;

    public ObjectPool ImpactSparks => impactSparks;

    public void PlayEffect(ObjectPool pool, Vector3 position, float intensity)
    {
        pool.Place<PooledEffect>(position).Play(intensity);
    }
}
