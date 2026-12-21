using UnityEngine;

// État abstrait de l'IA. L'IA ne fait rien tant que sa toupie ne peut pas combattre
public abstract class AiState : MonoBehaviour
{
    protected AiController controller;
    protected Top top;
    protected TopCommands commands;

    private void Awake()
    {
        controller = GetComponent<AiController>();
        top = GetComponent<Top>();
        commands = GetComponent<TopCommands>();
    }

    private void Update()
    {
        if (!top.CanFight) return;

        Act();

        if (controller.IsDecisionTick)
            ManageStateChange();
    }

    protected abstract void Act();
    protected abstract void ManageStateChange();

    protected void TryUseSuperAttack()
    {
        if (controller.IsDecisionTick && controller.ShouldUseSuperAttack())
            commands.RequestSuperAttack();
    }
}
