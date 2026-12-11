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

    public void Launch(float bulletSpeed, float bulletLifetime)
    {
        Vector3 direction = transform.forward;
        _rigidbody.linearVelocity = direction * bulletSpeed;
        Destroy(gameObject, bulletLifetime);
    }
}
