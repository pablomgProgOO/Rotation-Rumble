using UnityEngine;
// Point d'accès unique aux composants de la toupie. Le prefab de base Top a deux variantes :  PlayerTop
// avec PlayerTopInput et AiTop avec AiController et ses états
public class Top : MonoBehaviour
{
    [SerializeField] private bool isPlayer;
    [SerializeField] private Transform modelRoot;
    [SerializeField] private Transform powerRoot;
    [SerializeField] private float fallOutHeight = -3f;

    public TopCommands Commands { get; private set; }
    public TopCombatStats Stats { get; private set; }
    public TopStamina Stamina { get; private set; }
    public SuperGauge Gauge { get; private set; }
    public TopMovement Movement { get; private set; }
    public TopCollision Collision { get; private set; }
    public TopSuperAttack SuperAttack { get; private set; }
    public TopStatusEffects StatusEffects { get; private set; }
    public TopAnimation Visuals { get; private set; }
    public TopStateMachine StateMachine { get; private set; }

    public TopProfile Profile { get; private set; }
    public Top Opponent { get; private set; }

    public bool IsPlayer => isPlayer;
    public string DisplayName => Profile.DisplayName;
    public Vector3 Position => Movement.Position;
    public bool CanFight => StateMachine.IsFighting;
    public bool IsKnockedOut => StateMachine.CurrentId == TopStateId.KnockedOut;
    public bool HasFallenOut => transform.position.y < fallOutHeight;

    private void Awake()
    {
        Commands = GetComponent<TopCommands>();
        Stats = GetComponent<TopCombatStats>();
        Stamina = GetComponent<TopStamina>();
        Gauge = GetComponent<SuperGauge>();
        Movement = GetComponent<TopMovement>();
        Collision = GetComponent<TopCollision>();
        SuperAttack = GetComponent<TopSuperAttack>();
        StatusEffects = GetComponent<TopStatusEffects>();
        Visuals = GetComponent<TopAnimation>();
        StateMachine = GetComponent<TopStateMachine>();
    }

    public void Setup(TopProfile profile, ArenaProfile arena)
    {
        Profile = profile;
        gameObject.name = (isPlayer ? "PlayerTop " : "AiTop ") + profile.DisplayName;

        Stats.Configure(arena.ApplyBonus(profile.Stats));
        Stamina.DrainMultiplier = arena.StaminaDrainMultiplier;

        Instantiate(profile.ModelPrefab, modelRoot);
        SuperPower power = Instantiate(profile.PowerPrefab, powerRoot);
        // Le pouvoir est collé sur PowerRoot, peu importe la position
        // sauvegardée dans le prefab
        power.transform.localPosition = Vector3.zero;
        power.transform.localRotation = Quaternion.identity;
        SuperAttack.Configure(power);
    }

    // Appelée au début de chaque ronde
    public void ResetForRound(Transform spawnPoint, Top opponent)
    {
        gameObject.SetActive(true);
        Opponent = opponent;

        Movement.TeleportTo(spawnPoint.position, spawnPoint.rotation);
        Stamina.ResetFull(Stats.MaxStamina);
        Gauge.ResetGauge();
        StatusEffects.ClearAll();
        Collision.Disarm();
        SuperAttack.ResetPower();
        Commands.Clear();
        Visuals.ResetVisuals();
        StateMachine.ChangeState(TopStateId.Frozen);
    }

    public void StartFighting()
    {
        StateMachine.ChangeState(TopStateId.Spinning);
    }

    public void Freeze()
    {
        if (!IsKnockedOut)
            StateMachine.ChangeState(TopStateId.Frozen);
    }
}
