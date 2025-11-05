using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class Manager : MonoBehaviour
{
    public static Manager instance;
    public NavMeshSurface surface;
    public GameObject[] maps;
    private bool isSpawning = false; // 중복 스폰 방지
    public bool navReady { get; private set; } = false;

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
        int layerMask = (1 << LayerMask.NameToLayer("SpawnLimit")) | (1 << LayerMask.NameToLayer("Obstacle"));
        Vector3 fallback = GetRandomPosition();

        while (Physics.OverlapBox(fallback, new Vector3(0.7f, 1, 0.7f), Quaternion.identity, layerMask).Length != 0)
        {
            fallback = GetRandomPosition();
        }

        GameObject fallbackEnemy = Instantiate(enemyPrefab, fallback, Quaternion.identity, parent);
        fallbackEnemy.AddComponent<NavMeshAgent>();
        fallbackEnemy.GetComponent<NavMeshAgent>().speed = 2f;
        fallbackEnemy.GetComponent<Enemy>().target = shooter.transform;
    }

    public IEnumerator SetupEnvironment(int enemyCount)
    {
        if (isSpawning) yield break; // 이미 진행 중이라면 중복 방지
        isSpawning = true;
        navReady = false;

        DelEnemy();

        if (transform.childCount > 0)
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }

        yield return null;

        int num = Random.Range(0, maps.Length);
        GameObject map = Instantiate(maps[num], transform.position, Quaternion.identity, transform);

        // NavMeshSurface 찾기
        surface = map.GetComponentInChildren<NavMeshSurface>();
        if (surface == null)
        {
            Debug.LogError("⚠️ 맵에서 NavMeshSurface를 찾을 수 없습니다!");
            yield break;
        }

        surface.RemoveData();
        surface.BuildNavMesh();
        yield return null;
        navReady = true;

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy();
        }

        isSpawning = false;
        Debug.Log("✅ 맵, NavMesh, Enemy 스폰 완료");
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
