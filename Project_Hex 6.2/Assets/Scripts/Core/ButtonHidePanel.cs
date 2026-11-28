using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHidePanel  : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler
{

    [SerializeField] public GameObject Panel;
    [SerializeField] public GameObject Panel2;
    [SerializeField] public GameObject Panel3;
    public void OnPointerEnter(PointerEventData eventData)
    {

    }

    public void OnPointerExit(PointerEventData eventData)
    {

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (Panel != null)
        {
            if (Panel.activeSelf)
            {
                Panel.SetActive(false);
            }
            else if (!Panel.activeSelf)
            {
                Panel.SetActive(true);
            }            
        }

        if (Panel2 != null)
        {
            if (Panel2.activeSelf)
            {
                Panel2.SetActive(false);
            }
            else if (!Panel2.activeSelf)
            {
                Panel2.SetActive(true);
            }
        }

        if (Panel3 != null)
        {
            if (Panel3.activeSelf)
            {
                Panel3.SetActive(false);
            }
            else if (!Panel3.activeSelf)
            {
                Panel3.SetActive(true);
            }
        }
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {

    }
}
