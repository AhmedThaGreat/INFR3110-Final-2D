using UnityEngine;

// Base class for every alien. Squid, Crab and Octopus inherit from it.
public abstract class Alien : MonoBehaviour
{
    [SerializeField] private GameObject legsA;
    [SerializeField] private GameObject legsB;

    // Each type of alien is worth a different amount.
    public abstract int Points { get; }

    // Swaps the legs every time the formation takes a step.
    public void Animate()
    {
        legsA.SetActive(!legsA.activeSelf);
        legsB.SetActive(!legsA.activeSelf);
    }

    public void Die()
    {
        GameEvents.RaiseAlienDestroyed(this);
        Destroy(gameObject);
    }
}
