using UnityEngine;

public class Bloom : MonoBehaviour
{
    public float wakeDistance = 3f;
    public float growSpeed = 2f;
    public Light glow;
    public float noticeDistance = 8f;
    
    Transform player;
    Vector3 fullSize;
    bool blooming = false;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        fullSize = transform.localScale;
        transform.localScale = fullSize * 0.2f;
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, player.position) < wakeDistance)
        {
            blooming = true;
        }

        if (blooming)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, fullSize, growSpeed * Time.deltaTime);
        }
        
            float d = Vector3.Distance(transform.position, player.position);
            if (glow != null) glow.enabled = d < noticeDistance && !blooming;
    }
}