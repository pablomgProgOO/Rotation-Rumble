using UnityEngine;

// Elle vise le point de l'arène opposé au joueur plutôt que de foncer dans un mur.
public class AiFleeState : AiState
{
    private Vector3 arenaCenter;

    private void Start()
    {
        arenaCenter = Finder.BattleManager.ArenaCenter;
    }

    protected override void Act()
    {
        Vector3 awayFromOpponent = (top.Position - top.Opponent.Position).Flat().normalized;
        commands.SetAim(arenaCenter + awayFromOpponent * controller.FleeRadius);
        commands.SetThrust(true);
        TryUseSuperAttack();
    }

    protected override void ManageStateChange()
    {
        if (!controller.ShouldFlee)
            controller.ChangeState(AiStateId.Chase);
    }
}
