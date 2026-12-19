using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public enum PatrolBehavior 
    {
        Stationary,
        Cross
    }


    [SerializeField]
    private float enemySpeed = 3f;

    [SerializeField]
    private float enemyRotationSpeed = 200f;

    [SerializeField]
    private PatrolBehavior patrolType;

    [SerializeField]
    private float maxPatrolDistance = 5f;

    [SerializeField]
    private float minPatrolDistance = 1f;

    [SerializeField]
    private float patrolCooldown = 1.0f;

    [SerializeField]
    private LayerMask invalidTravel;



    private Vector3[] allPatrolDirections;
    private float[] maxPatrolDistances;
    private List<int> validPatrolIndexes;
    private Coroutine currentPatrol;


    private NavMeshAgent enemyAgent;

    private PlayerEntity activePlayer;
    private Transform playerPosition;

    

    private readonly WaitForFixedUpdate smoothPhysicsStep = new();

    private WaitForSeconds waitForPatrolCooldown;

    private float verticalThickness;

    private void Awake()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        enemyAgent.speed = enemySpeed;
        enemyAgent.angularSpeed = enemyRotationSpeed;

        activePlayer = FindAnyObjectByType<PlayerEntity>();
        playerPosition = activePlayer.transform;


        waitForPatrolCooldown = new WaitForSeconds(patrolCooldown);
        verticalThickness = GetComponent<BoxCollider>().size.z;
    }

    private void Start()
    {
        switch (patrolType)
        {
            case PatrolBehavior.Cross:
                currentPatrol = StartCoroutine(WanderAround());
                break;
            default:
                break;
        }
    }

    private IEnumerator WanderAround()
    {
        DeterminePatrolDirections();

        bool awayFromOrigin = false;

        while (true)
        {

            yield return waitForPatrolCooldown;

            enemyAgent.SetDestination(GetRandomWanderDirection(awayFromOrigin));

            awayFromOrigin = !awayFromOrigin;

            yield return null;

            while (enemyAgent.remainingDistance > enemyAgent.stoppingDistance && enemyAgent.hasPath)
            {
                yield return smoothPhysicsStep;
            }

        }
    }

    private void DeterminePatrolDirections()
    {
        allPatrolDirections = new Vector3[] { transform.forward, -transform.forward, -transform.right, transform.right.normalized, transform.position };
        maxPatrolDistances = new float[allPatrolDirections.Length];
        validPatrolIndexes = new();

        for (int i = 0; i < allPatrolDirections.Length - 1; i++)
        {
            maxPatrolDistances[i] = maxPatrolDistance;

            if (!Physics.Raycast(transform.position + Vector3.up, allPatrolDirections[i], out RaycastHit hit, maxPatrolDistance, invalidTravel))
            {
                validPatrolIndexes.Add(i);
            }
            else if (hit.distance >= minPatrolDistance) 
            {
                validPatrolIndexes.Add(i);
                maxPatrolDistances[i] = hit.distance - verticalThickness;
            }
        }
    }

    private Vector3 GetRandomWanderDirection(bool useOriginIndex)
    {
        int randomDirectionIndex = useOriginIndex ? allPatrolDirections.Length - 1 : validPatrolIndexes[Random.Range(0, validPatrolIndexes.Count - 1)];
        return allPatrolDirections[randomDirectionIndex] * maxPatrolDistances[randomDirectionIndex];
    }
}
