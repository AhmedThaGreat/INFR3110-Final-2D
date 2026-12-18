using UnityEngine;

// A bullet. The player and the aliens use the same script with different prefabs.
// It is pooled, so it turns itself off instead of being destroyed.
public class Projectile : MonoBehaviour
{
    public float speed = 10f;         // negative = goes down
    public bool firedByPlayer = true;

    void OnEnable()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.up * speed;
    }

    void Update()
    {
        if (Mathf.Abs(transform.position.y) > 5.2f) gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf) return;     // already hit something this frame

        if (firedByPlayer && other.TryGetComponent(out Alien alien))
        {
            alien.Die();
            gameObject.SetActive(false);
        }
        else if (!firedByPlayer && other.TryGetComponent(out PlayerCannon player))
        {
            player.TakeHit();
            gameObject.SetActive(false);
        }
        else if (other.CompareTag("Shield"))
        {
            Destroy(other.gameObject);          // each shot breaks one block
            gameObject.SetActive(false);
        }
    }
}
