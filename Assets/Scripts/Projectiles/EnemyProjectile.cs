using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    private Rigidbody _rigidbody;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Layer 충돌 설정으로 PlayerBody 및 Shield하고만 충돌한다
        Destroy(gameObject);
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Launch(float speed, float lifetime)
    {
        _rigidbody.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }
}
