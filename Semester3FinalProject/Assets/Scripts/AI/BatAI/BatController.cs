using System;
using UnityEngine;

public class BatController : AIController, IDamageable
{

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolTargets;
    [SerializeField] private float patrolSpeed;
    [SerializeField] private float targetReachDistance = 0.5f;
    private int patrolIndex;
    private Transform currentPatrolTarget;

    [Header("Chase")]
    [SerializeField] private float chaseSpeed = 5f;

    [Header("Detection")]
    [SerializeField] private float perceptionRange = 5f;
    [SerializeField] private LayerMask dwellerLayer;
    private Transform dwellerTarget;

    [Header("Timers")]
    [SerializeField] private float restDuration = 4f;
    private float restTimer;

    public Transform DwellerTarget
    {
        get => dwellerTarget;
        set => dwellerTarget = value;
    }

    [SerializeField] private int maxHealth;
    public int Health { get; set; }

    public Transform CurrentPatrolTarget => currentPatrolTarget;
    public float PerceptionRange => perceptionRange;
    public float RestDuration => restDuration;
    public float RestTimer
    {
        get => restTimer;
        set => restTimer = value;
    }

    private RestState restState;
    private PatrolState patrolState;
    private ChaseState chaseState;
    private DiedState diedState;

    public RestState RestState => restState;
    public PatrolState PatrolState => patrolState;
    public ChaseState ChaseState => chaseState;
    public DiedState DiedState => diedState;
    public  float PatrolSpeed => patrolSpeed;
    public float TargetReachDistance => targetReachDistance;
    public float ChaseSpeed => chaseSpeed;

    protected override void Awake()
    {
        base.Awake();

        Health = maxHealth;

        restState = new RestState(this);
        patrolState = new PatrolState(this);
        chaseState = new ChaseState(this);
        diedState = new DiedState(this);

        stateMachine.Initialize(restState);
    }

    public void SelectNextPatrolTarget()
    {
        if (patrolTargets.Length == 0)
        {
            return;
        }

        patrolIndex++;

        if (patrolIndex > patrolTargets.Length - 1)
        {
            patrolIndex = 0;
        }

        currentPatrolTarget = patrolTargets[patrolIndex];
    }

    public bool IsDwellerInRange()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            perceptionRange,
            dwellerLayer,
            QueryTriggerInteraction.Collide
        );

        Debug.Log("Colliders detected: " + hits.Length);

        foreach (Collider hit in hits)
        {
            DwellerController dweller =
                hit.GetComponentInParent<DwellerController>();

            if (dweller != null)
            {
                dwellerTarget = dweller.transform;
                Debug.Log("Bat detected the Cave Dweller!");
                return true;
            }
        }

        dwellerTarget = null;
        return false;
    }

    public override void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;

        rb.linearVelocity = direction * movementSpeed;
    }

        public void TakeDamage(int damage)
    {
         Health -= damage;
         
         Health = Mathf.Max(0, Health);

         Debug.Log("Dweller health" + Health);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Bat collided with: " + collision.gameObject.name);

        IDamageable target =
            collision.gameObject.GetComponentInParent<IDamageable>();

        if (target != null && collision.gameObject.GetComponentInParent<DwellerController>() != null)
        {
            Debug.Log("Bat damaged Dweller!");
            target.TakeDamage(1);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, perceptionRange);
    }
}
