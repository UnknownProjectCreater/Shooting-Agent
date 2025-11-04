using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;

public class Manager : MonoBehaviour
{
    public static Manager instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public Agent shooter;
    public GameObject enemyPrefab;
    public Transform parent;

    public void SpawnEnemy()
    {
        int layerMask = 1 << LayerMask.NameToLayer("SpawnLimit");
        Vector3 fallback = GetRandomPosition();
        GameObject fallbackEnemy = Instantiate(enemyPrefab, fallback, Quaternion.identity, parent);
        fallbackEnemy.GetComponent<Enemy>().target = shooter.transform;
        Collider[] hits = Physics.OverlapBox(fallbackEnemy.transform.position, new Vector3(0.7f, 1, 0.7f), Quaternion.identity, layerMask);

        while (hits.Length != 0)
        {
            fallback = GetRandomPosition();
            fallbackEnemy.transform.position = fallback;
            hits = Physics.OverlapBox(fallbackEnemy.transform.position, new Vector3(0.7f, 1, 0.7f), Quaternion.identity, layerMask);
        }
    }

    public Vector3 GetRandomPosition()
    {
        return new Vector3(Random.Range(-26f, -3f), -6.32420206f, Random.Range(-8.89f, 14.49f));
    }

    public void DelEnemy()
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }

    public bool IsEnd()
    {
        if (parent.childCount > 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
