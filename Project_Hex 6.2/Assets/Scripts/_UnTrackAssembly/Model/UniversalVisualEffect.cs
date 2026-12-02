using UnityEngine;
using UnityEngine.UI;

public class UniversalVisualEffects : MonoBehaviour
{
    [SerializeField] public SpriteRenderer spriteRenderer;
    [SerializeField] private Image UIImage;

    [SerializeField] private Material uiMaterialTemplate;

    private MaterialPropertyBlock propertyBlock;
    private Material UIMaterial;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UIImage = GetComponent<Image>();
        propertyBlock = new MaterialPropertyBlock();

        if (UIImage != null)
        {
            if (uiMaterialTemplate == null)
                uiMaterialTemplate = UIImage.material;

            if (uiMaterialTemplate != null)
            {
                UIMaterial = new Material(uiMaterialTemplate);
                UIImage.material = UIMaterial;
            }
            else
            {
                Debug.LogError(
                    "UniversalVisualEffects: Aucun matériau UI assigné !",
                    this
                );
            }
        }      
    }

    private static readonly int InertIntensity =
        Shader.PropertyToID("_InertIntensity");

    private static readonly int HollowIntensity =
        Shader.PropertyToID("_HollowIntensity");

    private static readonly int SelectedIntensity =
        Shader.PropertyToID("_SelectedIntensity");

    private static readonly int HandBorderIntensity =
        Shader.PropertyToID("_HandBorderIntensity");

    private static readonly int HasActivateIntensity =
        Shader.PropertyToID("_HasActivateIntensity");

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

    public void SetHandBorder(float value)
    {
        SetEffect(HandBorderIntensity, value);
    }

    public void SetHasActivateBorder(float value)
    {
        SetEffect(HasActivateIntensity, value);
    }

    private void SetEffect(int propertyId, float value)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(propertyId, Mathf.Clamp01(value));
            spriteRenderer.SetPropertyBlock(propertyBlock);
        }
        if (UIMaterial != null)
        {
            UIMaterial.SetFloat(propertyId, Mathf.Clamp01(value));
        }
    }

    private void OnDestroy()
    {
        if (UIMaterial != null)
        {
            Destroy(UIMaterial);
        }
    }
}