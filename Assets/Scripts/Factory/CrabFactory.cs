using UnityEngine;

public class CrabFactory : AlienFactory
{
    public Crab prefab;

    public override Alien CreateAlien(Transform parent, Vector3 localPosition)
    {
        Crab alien = Instantiate(prefab, parent);
        alien.transform.localPosition = localPosition;
        return alien;
    }
}
