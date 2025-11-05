using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public int startHealth = 100;
    public int currentHealth;
    private Vector3 startPosition;

    NavMeshAgent nav;
    public Transform target;

    void Start()
    {
        startPosition = transform.position;
        currentHealth = startHealth;
        nav = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        nav.SetDestination(target.position);
    }

    public void GetShot(int damage, ShootingAgent shooter)
    {
        ApplyDamage(damage, shooter);
    }

    private void ApplyDamage(int damage, ShootingAgent shooter)
    {
        startHealth -= damage;

        if (startHealth <= 0)
        {
            Die(shooter);
        }
    }

    private void Die(ShootingAgent shooter)
    {
        Debug.Log(message: "I died!");
        shooter.AddReward(1f);
        Destroy(gameObject);
    }

    public void Respawn()
    {
        currentHealth = startHealth;
        transform.position = new Vector3(startPosition.x, startPosition.y, Random.Range(12, -7));
    }
}
