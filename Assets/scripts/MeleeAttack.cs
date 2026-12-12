using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeAttack : MonoBehaviour
{
    [Header("Hitbox")]
    public float radius = 1f;
    public float forwardOffset = 1f;
    public float heightOffset = 1f;
    public LayerMask targetLayer;
    public float aimRange = 3f;
    public int damage = 1;

    [Header("Feedback")]
    public Animator animator;
    public GameEventSO swingEvent;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool pressedF = Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;

        if (clicked || pressedF)
        {
            FaceNearestTarget();
            animator.SetTrigger("Attack");

            if (swingEvent != null) swingEvent.Raise();

            Attack();
        }
    }

    private void FaceNearestTarget()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, aimRange, targetLayer);

        Collider closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider c in nearby)
        {
            float distance = (c.transform.position - transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = c;
            }
        }

        if (closest == null) return;

        Vector3 direction = closest.transform.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void Attack()
    {
        Collider[] hits = Physics.OverlapSphere(HitCenter(), radius, targetLayer);

        if (hits.Length == 0)
        {
            Debug.Log("Swing: nothing hit");
        }

        List<TargetDeath> alreadyHit = new List<TargetDeath>();

        foreach (Collider hit in hits)
        {
            TargetDeath target = hit.GetComponentInParent<TargetDeath>();
            if (target != null && !alreadyHit.Contains(target))
            {
                alreadyHit.Add(target);
                target.TakeHit(damage);
            }
        }
    }

    private Vector3 HitCenter()
    {
        return transform.position + transform.forward * forwardOffset + Vector3.up * heightOffset;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(HitCenter(), radius);
    }
}
