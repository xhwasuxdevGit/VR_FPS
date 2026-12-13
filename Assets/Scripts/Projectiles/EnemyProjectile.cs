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
        NotifyHit(collision.collider);
        Destroy(gameObject);
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void NotifyHit(Collider target)
    {
        if (target.TryGetComponent(out Shield shield))
        {
            shield.Block();
        }
        else if (target.TryGetComponent(out PlayerHP playerHP))
        {
            playerHP.TakeDamage();
        }
    }

    public void Launch(float speed, float lifetime)
    {
        _rigidbody.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }
}
