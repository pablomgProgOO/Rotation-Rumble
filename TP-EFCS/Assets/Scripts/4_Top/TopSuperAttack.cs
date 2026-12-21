using UnityEngine;

// Lance le superpouvoir de la toupie si la jauge le permet
public class TopSuperAttack : MonoBehaviour
{
    private Top top;
    private SuperGauge gauge;

    public SuperPower Power { get; private set; }
    public bool IsReady => Power != null && gauge.CanSpend(Power.GaugeCost) && Power.CanActivate();

    private void Awake()
    {
        top = GetComponent<Top>();
        gauge = GetComponent<SuperGauge>();
    }

    // Reçoit l'instance du prefab du pouvoir créée sous la toupie par Top.Setup
    public void Configure(SuperPower power)
    {
        Power = power;
        Power.Init(top);
    }

    public void ResetPower()
    {
        Power.ResetPower();
    }

    public bool TryActivate()
    {
        if (!IsReady) return false;

        gauge.TrySpend(Power.GaugeCost);
        Power.Activate();
        Finder.Sfx.Play(SfxId.SuperAttack);
        return true;
    }
}
