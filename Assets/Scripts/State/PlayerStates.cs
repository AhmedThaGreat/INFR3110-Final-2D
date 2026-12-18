using UnityEngine;

// STATE: each thing the cannon can be doing is its own class.
//   Active -> Destroyed      (hit by an alien bullet)
//   Destroyed -> Respawning  (after 1 second)
//   Respawning -> Active     (after blinking for 1.5 seconds)
public abstract class PlayerState
{
    protected PlayerCannon cannon;

    protected PlayerState(PlayerCannon cannon)
    {
        this.cannon = cannon;
    }

    public virtual void Enter() { }     // runs once when the state starts
    public virtual void Tick() { }      // runs every frame
    public virtual void Exit() { }      // runs once when the state ends
    public virtual void OnHit() { }     // does nothing unless the state says so
}

// Normal play: can move, shoot and be hit.
public class ActiveState : PlayerState
{
    public ActiveState(PlayerCannon cannon) : base(cannon) { }

    public override void Tick()
    {
        cannon.Move();
        if (Input.GetKey(KeyCode.Space)) cannon.Shoot();
    }

    public override void OnHit()
    {
        cannon.ChangeState(cannon.Destroyed);
        GameEvents.RaisePlayerHit(cannon.transform.position);
    }
}

// Hidden, and can't do anything.
public class DestroyedState : PlayerState
{
    private float timer;

    public DestroyedState(PlayerCannon cannon) : base(cannon) { }

    public override void Enter()
    {
        timer = 1f;
        cannon.ShowBody(false);
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) cannon.ChangeState(cannon.Respawning);
    }
}

// Back in the middle and blinking. Can move, but can't shoot or be hit.
public class RespawningState : PlayerState
{
    private float timer;

    public RespawningState(PlayerCannon cannon) : base(cannon) { }

    public override void Enter()
    {
        timer = 1.5f;
        cannon.GoToStart();
    }

    public override void Tick()
    {
        cannon.Move();
        cannon.ShowBody(Mathf.Repeat(timer, 0.2f) > 0.1f);

        timer -= Time.deltaTime;
        if (timer <= 0f) cannon.ChangeState(cannon.Active);
    }

    public override void Exit()
    {
        cannon.ShowBody(true);
    }
}
