using UnityEngine;

// FACTORY: the base factory. Each child class makes its own kind of alien.
// The formation only asks for "an Alien" and does not know which type it gets.
public abstract class AlienFactory : MonoBehaviour
{
    public abstract Alien CreateAlien(Transform parent, Vector3 localPosition);
}
