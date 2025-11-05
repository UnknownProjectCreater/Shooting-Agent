using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;

public class ShootingAgent : Agent
{
    public int score = 0;

    public Transform shootPoint;
    public int damage = 100;
    public float moveSpeed = 5f;
    public Enemy enemy;
    public float delayTime;

    private int stepsUntilShotAvailable = 0;
    private Vector3 startPosition;
    private Rigidbody rb;
    private bool agentDie;

    private float currentTime;

    [Header("Bullet Effect Settings")]
    public LineRenderer bulletLinePrefab;   // LineRenderer 프리팹
    public float bulletLineDuration = 0.05f; // 라인 유지 시간

    private void Shoot()
    {
        if (delayTime > currentTime)
        {
            return;
        }

        Vector3 direction = transform.forward;
        int layerMask = (1 << LayerMask.NameToLayer("Enemy")) | (1 << LayerMask.NameToLayer("Obstacle"));

        Debug.Log("Shot");
        Debug.DrawRay(shootPoint.position, direction * 5f, Color.green, 2f);

        if (Physics.Raycast(shootPoint.position, direction, out var hit, 200f, layerMask))
        {
            var enemy = hit.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.GetShot(damage, this);
            }
            else
            {
                // Obstacle 먼저 맞은 경우
                AddReward(-0.1f);
            }

            StartCoroutine(DrawBulletLine(shootPoint.position, hit.point));
        }
        else
        {
            // 아무것도 안 맞음
            AddReward(-0.1f);
            StartCoroutine(DrawBulletLine(shootPoint.position, shootPoint.position + direction * 100f));
        }

        currentTime = 0;
    }


    private IEnumerator DrawBulletLine(Vector3 start, Vector3 end)
    {
        LineRenderer line = Instantiate(bulletLinePrefab);
        line.SetPosition(0, start);
        line.SetPosition(1, end);

        line.enabled = true;
        yield return new WaitForSeconds(bulletLineDuration);
        Destroy(line.gameObject);
    }


    private void Delay()
    {
        currentTime += Time.deltaTime;
    }

    private void FixedUpdate()
    {
        Delay();

        if (Manager.instance.IsEnd())
        {
            AddReward(3f);
            EndEpisode();
        }
        else if (agentDie)
        {
            AddReward(-5.0f);
            EndEpisode();
        }

        AddReward(-0.0005f); // 이동/시간 페널티
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // Discrete 이동
        int moveX = actions.DiscreteActions[1]; // 0: 없음, 1: +X, 2: -X
        int moveZ = actions.DiscreteActions[0]; // 0: 없음, 1: +Z, 2: -Z
        int dir = actions.DiscreteActions[2];

        // Continuous 공격
        if (actions.ContinuousActions[0] >= 1f)
            Shoot();

        // 이동 벡터 계산
        Vector3 moveVector = Vector3.zero;

        if (moveX == 1) moveVector.x = 1;
        else if (moveX == 2) moveVector.x = -1;

        if (moveZ == 1) moveVector.z = 1;
        else if (moveZ == 2) moveVector.z = -1;

        if (dir == 1) transform.Rotate(new Vector3(0, 1, 0) * 150 * Time.fixedDeltaTime);
        else if (dir == 2) transform.Rotate(new Vector3(0, -1, 0) * 150 * Time.fixedDeltaTime);

        // 상대 이동량 적용
        Vector3 targetPos = rb.position + moveVector.normalized * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);
    }

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;

        startPosition = new Vector3(-15.09f, rb.position.y, 3f);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActionsOut = actionsOut.DiscreteActions;
        var continuousActionsOut = actionsOut.ContinuousActions;

        continuousActionsOut[0] = Input.GetKey(KeyCode.P) ? 1f : 0f;

        // 기본값
        discreteActionsOut[0] = 0;
        discreteActionsOut[1] = 0;

        // X축: W/S
        if (Input.GetKey(KeyCode.W)) discreteActionsOut[1] = 1;
        else if (Input.GetKey(KeyCode.S)) discreteActionsOut[1] = 2;

        // Z축: D/A
        if (Input.GetKey(KeyCode.D)) discreteActionsOut[0] = 2;
        else if (Input.GetKey(KeyCode.A)) discreteActionsOut[0] = 1;

        if (Input.GetKey(KeyCode.RightArrow)) discreteActionsOut[2] = 1;
        else if (Input.GetKey(KeyCode.LeftArrow)) discreteActionsOut[2] = 2;
    }

    public override void OnEpisodeBegin()
    {
        StartCoroutine(EpisodeSetupRoutine());
    }

    private IEnumerator EpisodeSetupRoutine()
    {
        // 환경 설정 시작
        yield return StartCoroutine(Manager.instance.SetupEnvironment(2));

        // NavMesh, 맵, 적이 모두 준비된 이후 초기화
        agentDie = false;
        transform.position = startPosition;
        rb.velocity = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            agentDie = true;
        }
    }
}
