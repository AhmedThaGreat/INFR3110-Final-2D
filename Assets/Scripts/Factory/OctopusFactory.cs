using UnityEngine;

public class OctopusFactory : AlienFactory
{
    [SerializeField] private Octopus prefab;

    public override Alien CreateAlien(Transform parent, Vector3 localPosition)
    {
        Octopus alien = Instantiate(prefab, parent);
        alien.transform.localPosition = localPosition;
        return alien;
    }
}
