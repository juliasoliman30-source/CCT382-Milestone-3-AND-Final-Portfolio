using System.Collections;
using UnityEngine;

public class TargetDeath : MonoBehaviour
{
    public int health = 3;
    public KillCounterSO killCounter;
    public GameEventSO hitEvent;
    public float flashDuration = 0.15f;
    public float dissolveDelay = 1f;
    public float dissolveDuration = 1f;

    private bool isDead;

    public void TakeHit(int damage)
    {
        if (isDead) return;

        health -= damage;
        Debug.Log(name + " was hit for " + damage + " (health left: " + Mathf.Max(health, 0) + ")");

        if (hitEvent != null) hitEvent.Raise();

        if (health > 0)
        {
            EnemyAI ai = GetComponent<EnemyAI>();
            if (ai != null) ai.OnHit();
        }

        StartCoroutine(Flash());

        if (health <= 0) Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log(name + " died");
        GetComponent<Collider>().enabled = false;

        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null) ai.Stop();

        StartCoroutine(Dissolve());
    }

    private IEnumerator Flash()
    {
        Material material = GetComponent<Renderer>().material;
        float amount = 1f;

        while (amount > 0f)
        {
            material.SetFloat("_FlashAmount", amount);
            amount -= Time.deltaTime / flashDuration;
            yield return null;
        }

        material.SetFloat("_FlashAmount", 0f);
    }

    private IEnumerator Dissolve()
    {
        yield return new WaitForSeconds(dissolveDelay);

        Material material = GetComponent<Renderer>().material;
        float time = 0f;

        while (time < dissolveDuration)
        {
            time += Time.deltaTime;
            material.SetFloat("_DissolveAmount", time / dissolveDuration);
            yield return null;
        }

        if (killCounter != null)
        {
            killCounter.RegisterKill(gameObject);
        }
        else
        {
            Debug.LogWarning(name + ": Kill Counter field is empty, so the kill did not count");
        }
        Destroy(gameObject);
    }
}
