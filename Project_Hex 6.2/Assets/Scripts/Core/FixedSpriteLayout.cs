using System.Collections;
using UnityEngine;

public class FixedSpriteLayout : MonoBehaviour
{
    [SerializeField] private float Spacing = 0.5f;
    [SerializeField] private float YPosition = 0f;

    public IEnumerator RefreshLayout()
    {
        yield return null;
        
        int count = transform.childCount;

        if (count == 0)
            yield break;

        float startX = -(count - 1) * Spacing / 2f;

        for (int i = 0; i < count; i++)
        {
            Transform child = transform.GetChild(i);

            child.localPosition = new Vector3(
                startX + i * Spacing,
                YPosition,
                child.localPosition.z
            );
        }
    }
}