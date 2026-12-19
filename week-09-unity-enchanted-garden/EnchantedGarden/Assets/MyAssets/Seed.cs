using UnityEngine;

public class Seed : MonoBehaviour
{
    public static int collected = 0;
    public float spinSpeed = 90f;

    void Update()
    {
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            collected++;
            Debug.Log("Seed collected: " + collected);
            Destroy(gameObject);
        }
    }
}