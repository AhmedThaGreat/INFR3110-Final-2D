using UnityEngine;

// A quick pop: spins and shrinks, then turns itself off so it can be reused.
public class Explosion : MonoBehaviour
{
    public float duration = 0.3f;

    private float timeLeft;

    void OnEnable()
    {
        timeLeft = duration;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;
        transform.localScale = Vector3.one * Mathf.Max(0f, timeLeft / duration);
        transform.Rotate(0f, 0f, 360f * Time.deltaTime);

        if (timeLeft <= 0f) gameObject.SetActive(false);
    }
}
