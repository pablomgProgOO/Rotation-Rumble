using UnityEngine;

// État abstrait de la toupie. Même structure d'Update que les états du TP2
public abstract class TopState : MonoBehaviour
{
    protected Top top;
    protected TopStateMachine stateMachine;
    protected TopCommands commands;
    protected TopMovement movement;
    protected TopStamina stamina;
    protected SuperGauge gauge;
    protected TopSuperAttack superAttack;
    protected TopAnimation topAnimation;

    // Vrai si la toupie doit tomber KO plus de stamina, ou (Suggestion de Claude) tombée hors de l'arène.
    protected bool IsOut => stamina.IsDepleted || top.HasFallenOut;

    private void Awake()
    {
        top = GetComponent<Top>();
        stateMachine = GetComponent<TopStateMachine>();
        commands = GetComponent<TopCommands>();
        movement = GetComponent<TopMovement>();
        stamina = GetComponent<TopStamina>();
        gauge = GetComponent<SuperGauge>();
        superAttack = GetComponent<TopSuperAttack>();
        topAnimation = GetComponent<TopAnimation>();
    }

    private void Update()
    {
        ManageStamina();
        Act();

        if (enabled)
            ManageStateChange();
    }

    protected abstract void ManageStamina();
    protected abstract void Act();
    protected abstract void ManageStateChange();
}
