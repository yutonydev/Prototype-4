using UnityEngine;

public class JumpEffect : MonoBehaviour
{
    [SerializeField] private float maxSize;
    [SerializeField] private float growTime;
    private float growTimer = 0;

    private void Awake()
    {
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        growTimer += Time.deltaTime;
        
        float newScale = Mathf.Lerp(0, maxSize, EaseOutCubic(growTimer / growTime));
        transform.localScale = new Vector3(newScale, newScale, 1);

        if (growTimer > growTime)
        {
            Destroy(gameObject);
        }
    }

    private float EaseOutCubic(float x) {
      return 1 - Mathf.Pow(1 - x, 3);
    }
}
