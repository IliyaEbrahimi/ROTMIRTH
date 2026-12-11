using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    IObjectPool<Bullet> pool;
    float life;
    Rigidbody rb;
    TrailRenderer[] trails;
    ParticleSystem[] systems;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        trails = GetComponentsInChildren<TrailRenderer>(true);
        systems = GetComponentsInChildren<ParticleSystem>(true);
    }

    public void Init(IObjectPool<Bullet> p, Vector3 pos, Quaternion rot, Vector3 velocity, float lifeTime)
    {
        pool = p;
        life = lifeTime;
        transform.SetPositionAndRotation(pos, rot);
        rb.position = pos; rb.rotation = rot;
        rb.linearVelocity = velocity;
        rb.angularVelocity = Vector3.zero;
        foreach (var t in trails) t.Clear();
        foreach (var s in systems) { s.Clear(); s.Play(); }
    }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) Release();
    }

    void OnTriggerEnter(Collider other) { Release(); }

    void Release()
    {
        if (!gameObject.activeSelf) return;
        pool.Release(this);
    }
}