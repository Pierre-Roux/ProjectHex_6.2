using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class DeckViewSystem : Singleton<DeckViewSystem>
{
    [SerializeField] public GameObject UIDeckViewPanel;
    [SerializeField] public GameObject UIDeckViewPanelContent;
    [SerializeField] public GameObject DisplayDeckZone;
    public void DisplayCards(List<Card> CardsToDisplay, bool DisplayExhaustedCardview)
    {
        CleanDisplay();
        // Instantiate new
        var randomized = new List<Card>(CardsToDisplay);
        randomized.Shuffle();

        foreach (var card in randomized)
        {
            CardView cardView = CardViewCreator.Instance.CreateUICardView(card, Vector3.zero, Quaternion.identity, UIDeckViewPanelContent.transform);
            if (DisplayExhaustedCardview)
            {
                cardView.gameObject.layer = LayerMask.NameToLayer("ExhaustedCardView");
            }
            cardView.gameObject.GetComponent<SortingGroup>().sortingLayerName = "UI";
            cardView.IsDeckViewCard = true;
        }
    }

    public void CleanDisplay()
    {
        // Clean previous
        foreach (Transform child in UIDeckViewPanelContent.transform)
            Destroy(child.gameObject);
    }

    public void CloseDeckView()
    {            
        DisplayDeckZone.SetActive(false);
        CleanDisplay();
    }
}
