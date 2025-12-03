using System.Collections;
using UnityEngine;

public class LightEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Material lightMaterial;
    [SerializeField] private Shader lightShader;

    [Header("Config")]
    [SerializeField] private float activationTime;

    private Material mat;
    private bool active = false;

    void Start()
    {
        mat = new Material(lightShader);
        mat.SetFloat("_Strength", 0);
        mat.SetColor("_Color", lightMaterial.color);
        mat.SetFloat("_TileScale", lightMaterial.GetFloat("_TileScale"));
        gameObject.GetComponent<SpriteRenderer>().material = mat;

        GameState.Instance.OnPhaseChange += PhaseChange;
    }

    private void PhaseChange(GamePhase newPhase)
    {
        StopAllCoroutines();
        StartCoroutine(ChangeState(0));
        active = false;
    }

    IEnumerator ChangeState(float goalStrength)
    {
        float startStrength = mat.GetFloat("_Strength");
        if (startStrength == goalStrength) yield break;

        float timer = 0;
        while (timer < activationTime)
        {
            timer += Time.deltaTime;

            float newStrength = Mathf.Lerp(startStrength, goalStrength, EaseOutCubic(timer / activationTime));
            mat.SetFloat("_Strength", newStrength);
            yield return null;
        }
        mat.SetFloat("_Strength", goalStrength);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!active)
            {
                StopAllCoroutines();
                StartCoroutine(ChangeState(1));
            }
            active = true;
        }
    }
    private float EaseOutCubic(float x)
    {
        return 1 - Mathf.Pow(1 - x, 3);
    }
}
