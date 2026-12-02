
using UnityEngine;

public class BambooWall : MonoBehaviour
{
    [Header("’e‚ğÁ‚µ‚½‚Æ‚«‚ÌSE")]
    [SerializeField] AudioClip hitSE;

    // “¯‚¶’e‚Æ‚Ìd•¡”»’è‚ğ–h~
    void OnTriggerEnter2D(Collider2D other)
    {
        CheckBullet(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckBullet(collision.gameObject);
    }

    void CheckBullet(GameObject bullet)
    {
        if (!bullet.CompareTag("Bullet"))
            return;

        // SE‚ğÄ¶
        if (hitSE != null)
        {
            AudioSource.PlayClipAtPoint(
                hitSE,
                transform.position
            );
        }

        // ’e‚¾‚¯”j‰ó
        Destroy(bullet);
    }
}
