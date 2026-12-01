using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HitFlash : MonoBehaviour
{
    static readonly int FlashAmount = Shader.PropertyToID("_FlashAmount");
    static readonly int FlashColor  = Shader.PropertyToID("_FlashColor");

    [SerializeField] Color flashColor = Color.white;
    [SerializeField] float duration = 0.12f;

    SpriteRenderer sr;
    MaterialPropertyBlock mpb;
    Coroutine routine;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        mpb = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!JuiceManager.Enabled || !isActiveAndEnabled) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        float t = 0f;
        while (t < duration)
        {
            Apply(1f - t / duration);
            t += Time.unscaledDeltaTime; 
            yield return null;
        }
        Apply(0f);
        routine = null;
    }

    void Apply(float amount)
    {
        sr.GetPropertyBlock(mpb); 
        mpb.SetFloat(FlashAmount, amount);
        mpb.SetColor(FlashColor, flashColor);
        sr.SetPropertyBlock(mpb);
    }

    void OnDisable()
    {
        if (sr) Apply(0f);
    }
}
