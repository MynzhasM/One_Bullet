using UnityEngine;

public class Shoot : MonoBehaviour
{
    [Header("Links")]
    public GameObject bulletPrefab;
    public Transform shootPoint;
    public Transform arrow;
    public GameObject aimSystem;

    [Header("Animation")]
    public string shootTriggerName = "Shoot";

    [Header("Tuning")]
    public float speed = 10f;

    [Header("Bullet visual orientation fix")]
    public Vector3 bulletRotationOffset = new Vector3(90f, 0f, 0f);

    private Collider playerCol;
    private GameObject currentBullet;
    private Animator anim;

    void Awake()
    {
        playerCol = GetComponent<Collider>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            Fire();
    }

    void Fire()
    {
        if (currentBullet != null)
            return;

        if (bulletPrefab == null || shootPoint == null || arrow == null)
        {
            Debug.LogError("Shoot: Assign bulletPrefab, shootPoint and arrow in Inspector!");
            return;
        }

        // проиграть анимацию выстрела
        if (anim != null)
            anim.SetTrigger(shootTriggerName);

        // скрываем прицел
        if (aimSystem != null)
            aimSystem.SetActive(false);

        currentBullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);

        Collider bulletCol = currentBullet.GetComponent<Collider>();
        if (playerCol != null && bulletCol != null)
            Physics.IgnoreCollision(playerCol, bulletCol);

        Rigidbody rb = currentBullet.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Shoot: Bullet prefab has no Rigidbody!");
            Destroy(currentBullet);
            currentBullet = null;
            if (aimSystem != null) aimSystem.SetActive(true);
            return;
        }

        Vector3 dir = arrow.forward;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f)
            dir = transform.forward;

        dir = dir.normalized;

        rb.linearVelocity = dir * speed;

        currentBullet.transform.rotation =
            Quaternion.LookRotation(dir, Vector3.up) *
            Quaternion.Euler(bulletRotationOffset);
    }

    public void ClearBullet()
    {
        currentBullet = null;

        if (aimSystem != null)
            aimSystem.SetActive(true);
    }
}