using System.Collections.Generic;
public class EnemyRetrieveExhaustedGA : GameAction
{
    public List<Card> cardTargets { get; set; }
    public bool InHand { get; set;}

    public EnemyRetrieveExhaustedGA(List<Card> targets_Cards = null,bool inHand = false)
    {
        cardTargets = targets_Cards;
        InHand = inHand;
    }     
}
