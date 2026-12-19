public class RegisterLinkedEffectGA : GameAction
{
    public Effect ParentEffect { get; }

    public RegisterLinkedEffectGA(Effect parentEffect)
    {
        ParentEffect = parentEffect;
        ActivateToolTip = false;
        // Actionner et SourceEffect volontairement non renseignés : si ton ActionSystem annule les GA
        // dont l'acteur est mort, on ne veut pas perdre le lié d'un effet OnSelfDeath.
    }
}