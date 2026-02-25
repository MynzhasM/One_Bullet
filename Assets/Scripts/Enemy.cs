using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float destroyDelay = 2.0f;   // поставь примерно длину Death
    private Animator anim;
    private bool dead;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (dead) return;

        if (collision.gameObject.CompareTag("Bullet"))
        {
            Die();
        }
    }

    void Die()
    {
        dead = true;

        // запускаем анимацию смерти
        if (anim != null)
            anim.SetTrigger("Die");

        // отключим коллайдеры чтобы труп не мешал пуле/стенам
        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        // фиксируем физику
        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        Destroy(gameObject, destroyDelay);
    }
}