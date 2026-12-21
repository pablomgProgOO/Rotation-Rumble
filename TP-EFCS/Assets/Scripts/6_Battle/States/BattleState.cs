using UnityEngine;

// État abstrait du combat. La plupart des états sont minutés : ils attendent une durée puis passent au suivant
// Time.deltaTime est utilisé, donc la pause fige aussi les minuteries.

// Entrée dans l'état : OnEnable (remet la minuterie à 0, puis appelle Enter) Sortie : OnDisable
public abstract class BattleState : MonoBehaviour
{
    protected BattleManager manager;
    protected BattleHud hud;
    protected float timer;

    private void Awake()
    {
        manager = GetComponent<BattleManager>();
    }

    private void OnEnable()
    {
        hud = manager.Hud;
        timer = 0;
        Enter();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        Act();

        if (enabled)
            ManageStateChange();
    }

    // Ce que l'état fait en devenant actif (appelée par OnEnable).
    protected virtual void Enter() { }

    protected virtual void Act() { }

    protected abstract void ManageStateChange();
}
