using UnityEngine;

public class CrabFactory : AlienFactory
{
    [SerializeField] private Crab prefab;

    public override Alien CreateAlien(Transform parent, Vector3 localPosition)
    {
        Crab alien = Instantiate(prefab, parent);
        alien.transform.localPosition = localPosition;
        return alien;
    }
}
