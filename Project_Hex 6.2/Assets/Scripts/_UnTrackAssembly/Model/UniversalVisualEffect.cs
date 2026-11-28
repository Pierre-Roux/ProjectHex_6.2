using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class UniversalVisualEffects : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    private static readonly int InertIntensity =
        Shader.PropertyToID("_InertIntensity");

    private static readonly int HollowIntensity =
        Shader.PropertyToID("_HollowIntensity");

    private static readonly int SelectedIntensity =
        Shader.PropertyToID("_SelectedIntensity");

    public void SetInert(float value)
    {
        SetEffect(InertIntensity, value);
    }

    public void SetHollow(float value)
    {
        SetEffect(HollowIntensity, value);
    }

    public void SetSelected(float value)
    {
        SetEffect(SelectedIntensity, value);
    }

    private void SetEffect(int propertyId, float value)
    {
        spriteRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetFloat(
            propertyId,
            Mathf.Clamp01(value)
        );

        spriteRenderer.SetPropertyBlock(propertyBlock);
    }
}