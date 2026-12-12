using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private enum State { Patrol, Alert, Investigate, Chase, Attack }
    private State state = State.Patrol;

    [Header("Patrol")]
    public Transform[] waypoints;
    public float patrolSpeed = 2f;

    [Header("Vision")]
    public Transform player;
    public float viewDistance = 10f;
    public float viewAngle = 90f;

    [Header("Alert / Investigate")]
    public float alertTime = 1f;
    public float investigateSpeed = 3f;
    public float lookAroundTime = 3f;

    [Header("Chase / Attack")]
    public float chaseSpeed = 4f;
    public float loseSightTime = 2f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 1f;
    public HealthSO playerHealth;

    [Header("Telegraphing")]
    public Renderer bodyRenderer;
    public Material normalMaterial;
    public Material suspiciousMaterial;
    public Material alertMaterial;
    public TMP_Text indicator;

    private NavMeshAgent agent;
    private int waypointIndex;
    private float stateTimer;
    private float searchTimer;
    private float timeSinceSeen;
    private float nextAttackTime;
    private Vector3 lastKnownPosition;
    private bool canSee;
    private Material currentMaterial;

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
        canSee = CanSeePlayer();
        if (canSee)
        {
            lastKnownPosition = player.position;
            timeSinceSeen = 0f;
        }
        else
        {
            timeSinceSeen += Time.deltaTime;
        }

        stateTimer += Time.deltaTime;

        switch (state)
        {
            case State.Patrol: Patrol(); break;
            case State.Alert: Alert(); break;
            case State.Investigate: Investigate(); break;
            case State.Chase: Chase(); break;
            case State.Attack: Attack(); break;
        }
    }

    private void LateUpdate()
    {
        if (indicator != null && Camera.main != null)
        {
            indicator.transform.rotation = Camera.main.transform.rotation;
        }
    }

    private void Patrol()
    {
        if (canSee)
        {
            SetState(State.Alert);
            return;
        }

        if (waypoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            agent.SetDestination(waypoints[waypointIndex].position);
        }
    }

    private void Alert()
    {
        FaceTarget(lastKnownPosition);

        if (!canSee)
        {
            SetState(State.Investigate);
        }
        else if (stateTimer >= alertTime)
        {
            SetState(State.Chase);
        }
    }

    private void Investigate()
    {
        if (canSee)
        {
            SetState(State.Chase);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            transform.Rotate(0f, 90f * Time.deltaTime, 0f);
            searchTimer += Time.deltaTime;

            if (searchTimer >= lookAroundTime) SetState(State.Patrol);
        }
    }

    private void Chase()
    {
        agent.SetDestination(lastKnownPosition);

        if (FlatDistance() <= attackRange)
        {
            SetState(State.Attack);
        }
        else if (timeSinceSeen > loseSightTime)
        {
            SetState(State.Investigate);
        }
    }

    private void Attack()
    {
        FaceTarget(player.position);

        if (FlatDistance() > attackRange * 1.3f)
        {
            SetState(State.Chase);
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            playerHealth.Subtract(attackDamage);
        }
    }


    private void SetState(State newState)
    {
        state = newState;
        stateTimer = 0f;
        searchTimer = 0f;

        agent.isStopped = (state == State.Alert || state == State.Attack);

        switch (state)
        {
            case State.Patrol:
                agent.speed = patrolSpeed;
                SetLook(normalMaterial, "", Color.white);
                if (waypoints.Length > 0) agent.SetDestination(waypoints[waypointIndex].position);
                break;

            case State.Alert:
                SetLook(suspiciousMaterial, "!", Color.yellow);
                break;

            case State.Investigate:
                agent.speed = investigateSpeed;
                agent.SetDestination(lastKnownPosition);
                SetLook(suspiciousMaterial, "?", Color.yellow);
                break;

            case State.Chase:
                agent.speed = chaseSpeed;
                SetLook(alertMaterial, "!", Color.red);
                break;

            case State.Attack:
                SetLook(alertMaterial, "!", Color.red);
                break;
        }

        Debug.Log(name + " -> " + state);
    }

    private void SetLook(Material material, string icon, Color iconColor)
    {
        if (bodyRenderer != null && material != null && material != currentMaterial)
        {
            bodyRenderer.material = material;
            currentMaterial = material;
        }

        if (indicator != null)
        {
            indicator.text = icon;
            indicator.color = iconColor;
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

    private float FlatDistance()
    {
        Vector3 offset = player.position - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }

    private void FaceTarget(Vector3 position)
    {
        Vector3 direction = position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
        }
    }

    public void OnHit()
    {
        if (state == State.Chase || state == State.Attack) return;

        lastKnownPosition = player.position;
        timeSinceSeen = 0f;
        SetState(State.Chase);
    }

    public void Stop()
    {
        agent.isStopped = true;
        enabled = false;
        if (indicator != null) indicator.text = "";
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 eye = transform.position + Vector3.up;
        Vector3 left = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(eye, eye + left * viewDistance);
        Gizmos.DrawLine(eye, eye + right * viewDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
