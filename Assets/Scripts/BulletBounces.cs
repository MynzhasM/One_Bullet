using UnityEngine;

public class BulletBounces : MonoBehaviour
{
    public int maxBounces = 3;
    private int bounces = 0;

    private void OnCollisionEnter(Collision collision)
    {
        // Если попали во врага — уничтожаем пулю сразу
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            return;
        }

        // Если попали в стену — считаем рикошет
        if (collision.gameObject.CompareTag("Wall"))
        {
            bounces++;

            if (bounces >= maxBounces)
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        Shoot shooter = FindObjectOfType<Shoot>();
        if (shooter != null)
            shooter.ClearBullet();
    }
}