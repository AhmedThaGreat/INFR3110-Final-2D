using UnityEngine;

public class SquidFactory : AlienFactory
{
    public Squid prefab;

    public override Alien CreateAlien(Transform parent, Vector3 localPosition)
    {
        Squid alien = Instantiate(prefab, parent);
        alien.transform.localPosition = localPosition;
        return alien;
    }
}
