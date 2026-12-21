// État final : la toupie est arrêtée et ne fait plus rien
// Le BattleFightState détecte ce changement et termine la ronde
public class KnockedOutTopState : TopState
{
    private void OnEnable()
    {
        movement.StopSteering();
        topAnimation.SetKnockedOut();
        Finder.Sfx.Play(SfxId.KnockOut);
    }

    protected override void ManageStamina() { }

    protected override void Act() { }

    protected override void ManageStateChange() { }
}
