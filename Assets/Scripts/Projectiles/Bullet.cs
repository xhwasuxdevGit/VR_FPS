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
        // Layer 충돌 설정을 통해 총알은 Enemy하고만 충돌 가능
        if(collision.gameObject.TryGetComponent(out Drone drone) )
        {
            // 총알 데미지는 일반 드론에게만 적용
            drone.TakeDamage();
        }
        
        // 데미지 처리와 상관없이 모든 드론과 충돌시 총알 소멸
        Destroy(gameObject);
    }

    public void Launch(float bulletSpeed, float bulletLifetime)
    {
        Vector3 direction = transform.forward;
        _rigidbody.linearVelocity = direction * bulletSpeed;
        Destroy(gameObject, bulletLifetime);
    }
}
