using UnityEngine;

// The player. It holds the current state and switches between them.
// What the cannon can do (move, shoot, get hit) depends on the state.
[SelectionBase]     // clicking any part in the Scene view selects the whole cannon
public class PlayerCannon : MonoBehaviour
{
    public float speed = 6f;
    public float sideLimit = 6.3f;
    public float fireCooldown = 0.4f;
    public Projectile bulletPrefab;
    public GameObject body;       // the visible part of the cannon

    private ObjectPool<Projectile> bullets;
    private Vector3 startPosition;
    private float nextFireTime;

    public PlayerState Current { get; private set; }

    // One object per state, made once and reused.
    public ActiveState Active { get; private set; }
    public DestroyedState Destroyed { get; private set; }
    public RespawningState Respawning { get; private set; }

    void Awake()
    {
        startPosition = transform.position;
        bullets = new ObjectPool<Projectile>(bulletPrefab, 5);

        Active = new ActiveState(this);
        Destroyed = new DestroyedState(this);
        Respawning = new RespawningState(this);
    }

    void Start()
    {
        ChangeState(Active);
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;
        Current.Tick();
    }

    public void ChangeState(PlayerState next)
    {
        if (Current != null) Current.Exit();
        Current = next;
        Current.Enter();
    }

    // Called by an alien bullet. The state decides what happens.
    public void TakeHit()
    {
        Current.OnHit();
    }

    // ---- Things the states can ask the cannon to do ----

    public void Move()
    {
        float x = transform.position.x + Input.GetAxisRaw("Horizontal") * speed * Time.deltaTime;
        x = Mathf.Clamp(x, -sideLimit, sideLimit);
        transform.position = new Vector3(x, startPosition.y, 0f);
    }

    public void Shoot()
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireCooldown;
        bullets.Get(transform.position + Vector3.up * 0.4f);
    }

    public void ShowBody(bool visible) { body.SetActive(visible); }
    public void GoToStart() { transform.position = startPosition; }
}
