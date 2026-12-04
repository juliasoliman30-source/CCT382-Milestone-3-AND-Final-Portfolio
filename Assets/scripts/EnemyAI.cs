using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private enum State { Patrol, Chase }
    private State state = State.Patrol;

    [Header("Patrol")]
    public Transform[] waypoints;
    public float patrolSpeed = 2f;

    [Header("Vision")]
    public Transform player;
    public float viewDistance = 10f;
    public float viewAngle = 90f;

    [Header("Chase")]
    public float chaseSpeed = 4f;
    public float attackRange = 1.5f;
    public float attackDamage = 10f;
    public float attackCooldown = 1f;
    public HealthSO playerHealth;

    [Header("Look")]
    public Renderer bodyRenderer;
    public Material normalMaterial;
    public Material alertMaterial;

    private NavMeshAgent agent;
    private int waypointIndex;
    private float nextAttackTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null) player = GameObject.FindWithTag("Player").transform;
    }

    private void Start()
    {
        SetState(State.Patrol);
    }

    private void Update()
    {
        if (state == State.Patrol) Patrol();
        else Chase();
    }

    private void Patrol()
    {
        if (CanSeePlayer())
        {
            SetState(State.Chase);
            return;
        }

        if (waypoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            agent.SetDestination(waypoints[waypointIndex].position);
        }
    }

    private void Chase()
    {
        agent.SetDestination(player.position);

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            playerHealth.Subtract(attackDamage);
        }
    }

    private bool CanSeePlayer()
    {
        Vector3 eye = transform.position + Vector3.up;
        Vector3 target = player.position + Vector3.up;
        Vector3 direction = target - eye;


        if (Vector3.Angle(transform.forward, direction) > viewAngle / 2f) return false;

        RaycastHit hit;
        if (Physics.Raycast(eye, direction, out hit, viewDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform.CompareTag("Player");
        }
        return false;
    }

    private void SetState(State newState)
    {
        state = newState;

        if (state == State.Patrol)
        {
            agent.speed = patrolSpeed;
            if (bodyRenderer != null) bodyRenderer.material = normalMaterial;
            if (waypoints.Length > 0) agent.SetDestination(waypoints[waypointIndex].position);
        }
        else
        {
            Debug.Log(name + " spotted the player!");
            agent.speed = chaseSpeed;
            if (bodyRenderer != null) bodyRenderer.material = alertMaterial;
        }
    }

    public void Stop()
    {
        agent.isStopped = true;
        enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 eye = transform.position + Vector3.up;
        Vector3 left = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(eye, eye + left * viewDistance);
        Gizmos.DrawLine(eye, eye + right * viewDistance);
    }
}
