using UnityEditor.SettingsManagement;
using UnityEngine;

public class DwellerController : AIController, IDamageable
{

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    public int Health { get; set; }

    [Header("Movement")]
    [SerializeField] private float movingSpeed;
    [SerializeField] private float fleeSpeed;
    [SerializeField] private float flareReachDistance;

    [Header("Flare Detection")]
    [SerializeField] private float flarePerceptionRange;
    private Transform flareTarget;

    [Header("Bat Perception")]
    [SerializeField] private float batPerceptionRange;
    [SerializeField] private LayerMask batLayer;
    private Transform batTarget;

    [Header("Flee Settings")]
    [SerializeField] private float fleeDuration = 3f;
    private float fleeTimer;
    private int scareCount = 1;
    private bool calmClick;
    private bool isFleeing;


    private IdleState idleState;
    private MovingState movingState;
    private FleeState fleeState;
    private DeadState deadState;


    public IdleState IdleState => idleState;
    public MovingState MovingState => movingState;
    public FleeState FleeState => fleeState;
    public DeadState DeadState => deadState;

    public float MovingSpeed => movingSpeed;
    public float FleeSpeed => fleeSpeed;
    public float FlareReachDistance => flareReachDistance;

    public float FlarePerceptionRange => flarePerceptionRange;
    public Transform FlareTarget
    {
        get => flareTarget;
        set => flareTarget = value;
    }

    public bool FlareExists => flareTarget != null;

    public Transform BatTarget
    {
        get => batTarget;
        set => batTarget = value;
    }

    public float BatPerceptionRange => batPerceptionRange;

    public float FleeDuration => fleeDuration;
    public float FleeTimer
    {
        get => fleeTimer;
        set => fleeTimer = value;
    }

    public int ScareCount
    {
        get => scareCount;
        set => scareCount = value;
    }

    public bool CalmClick
    {
        get => calmClick;
        set => calmClick = value;
    }

    public bool IsFleeing
    {
        get => isFleeing;
        set => isFleeing = value;
    }
    
    protected override void Awake()
    {
        base.Awake();

        Health = maxHealth;

        idleState = new IdleState(this);
        movingState = new MovingState(this);
        fleeState = new FleeState(this);
        deadState = new DeadState(this);

        stateMachine.Initialize(idleState);
    }

    public bool BatIsInRange()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            batPerceptionRange,
            batLayer,
            QueryTriggerInteraction.Collide
        );
        Debug.Log(hits.Length);

        foreach (Collider hit in hits)
        {
            BatController bat = hit.GetComponentInParent<BatController>();

            if (bat != null)
            {
                batTarget = bat.transform;
                return true;
            }
        }

        batTarget = null;
        return false;
    }

    public bool FindFlare()
    {
        GameObject flare = GameObject.FindGameObjectWithTag("Flare");

        if (flare == null)
        {
            flareTarget = null;
            return false;
        }

        float distance = Vector3.Distance(transform.position, flare.transform.position);

        if (distance <= flarePerceptionRange)
        {
            flareTarget = flare.transform;

            return true;
        }

        return false;
    }

    public Vector3 GetFleeDirection()
    {
        if (batTarget == null)
        {
            return Vector3.zero;
        }

        return (transform.position - batTarget.position).normalized;
    }

    public void TakeDamage(int damage)
    {
         Health -= damage;
         
         Health = Mathf.Max(0, Health);

         Debug.Log("Dweller health" + Health);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(transform.position, batPerceptionRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, flarePerceptionRange);
    }
}
