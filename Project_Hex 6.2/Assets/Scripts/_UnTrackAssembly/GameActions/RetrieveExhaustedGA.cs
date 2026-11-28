using System.Collections.Generic;
public class RetrieveExhaustedGA : GameAction
{
    public List<Card> cardTargets { get; set; }
    public bool InHand { get; set;}

    public RetrieveExhaustedGA(List<Card> targets_Cards = null,bool inHand = false)
    {
        cardTargets = targets_Cards;
        InHand = inHand;
    }    
}
