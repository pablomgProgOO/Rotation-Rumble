// Toupie immobile : pendant la présentation, le décompte et entre les manches
public class FrozenTopState : TopState
{
    private void OnEnable()
    {
        movement.Stop();
    }

    protected override void ManageStamina() { }

    protected override void Act() { }

    protected override void ManageStateChange() { }
}
