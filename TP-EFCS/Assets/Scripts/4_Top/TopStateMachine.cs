using UnityEngine;

public enum TopStateId
{
    Frozen,
    Spinning,
    Wobbling,
    Charging,
    KnockedOut
}

// Contexte de la machine à états de la toupie (élément de complexité E-01).

//  Frozen: avant le « Go » et après la fin de la manche, ignore les commandes
//  Spinning: état normal du combat
//  Wobbling: stamina basse, contrôle réduit, animation de vacillement
//  Charging: superpouvoir de charge, fonce vers l'avant
//  KnockedOut: stamina à 0 ou sortie de l'arène
public class TopStateMachine : MonoBehaviour
{
    private FrozenTopState frozenState;
    private SpinningTopState spinningState;
    private WobblingTopState wobblingState;
    private ChargingTopState chargingState;
    private KnockedOutTopState knockedOutState;
    private TopState currentState;

    public TopStateId CurrentId { get; private set; } = TopStateId.Frozen;
    public ChargePower ActiveCharge { get; private set; }

    public string CurrentStateName
    {
        get
        {
            if (currentState == null)
                return "None";

            return currentState.GetType().Name;
        }
    }

    public bool IsFighting =>
        currentState != null &&
        (CurrentId == TopStateId.Spinning || CurrentId == TopStateId.Wobbling || CurrentId == TopStateId.Charging);

    public float ImpactMultiplier => CurrentId == TopStateId.Charging ? ActiveCharge.ImpactMultiplier : 1f;

    private void Awake()
    {
        frozenState = GetComponent<FrozenTopState>();
        spinningState = GetComponent<SpinningTopState>();
        wobblingState = GetComponent<WobblingTopState>();
        chargingState = GetComponent<ChargingTopState>();
        knockedOutState = GetComponent<KnockedOutTopState>();

        frozenState.enabled = false;
        spinningState.enabled = false;
        wobblingState.enabled = false;
        chargingState.enabled = false;
        knockedOutState.enabled = false;
    }

    public void StartCharge(ChargePower charge)
    {
        ActiveCharge = charge;
        ChangeState(TopStateId.Charging);
    }

    public void ChangeState(TopStateId next)
    {
        if (currentState != null)
            currentState.enabled = false;

        CurrentId = next;
        switch (next)
        {
            case TopStateId.Spinning:
                currentState = spinningState;
                break;
            case TopStateId.Wobbling:
                currentState = wobblingState;
                break;
            case TopStateId.Charging:
                currentState = chargingState;
                break;
            case TopStateId.KnockedOut:
                currentState = knockedOutState;
                break;
            default:
                currentState = frozenState;
                break;
        }

        currentState.enabled = true;
    }
}
