using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody _rigidbody;

    private void Awake()
    {
        CacheComponents();
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.TryGetComponent(out Drone drone) )
        {
            drone.TakeDamage();
            // Layer 충돌 설정을 통해 총알은 Enemy하고만 충돌 가능
            Destroy(gameObject);
        }
    }

    public void Launch(float bulletSpeed, float bulletLifetime)
    {
        Vector3 direction = transform.forward;
        _rigidbody.linearVelocity = direction * bulletSpeed;
        Destroy(gameObject, bulletLifetime);
    }
}
