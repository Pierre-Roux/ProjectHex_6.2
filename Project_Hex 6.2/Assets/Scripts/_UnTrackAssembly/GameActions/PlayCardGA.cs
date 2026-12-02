using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayCardGA : GameAction
{
    public CardView CardView { get; set; }

    public PlayCardGA(CardView cardView)
    {
        CardView = cardView;
    }

}
