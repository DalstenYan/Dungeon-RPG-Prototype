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
    private float patrolDistance = 5f;

    [SerializeField]
    private float patrolCooldown = 1.0f;

    [SerializeField]
    private LayerMask invalidTravel;

    private NavMeshAgent enemyAgent;

    private PlayerEntity activePlayer;
    private Transform playerPosition;

    private Vector3[] allWanderDirections;
    private List<int> validPatrolIndexes;

    private readonly WaitForFixedUpdate smoothPhysicsStep = new();

    private WaitForSeconds waitForPatrolCooldown;

    private void Awake()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        enemyAgent.speed = enemySpeed;
        enemyAgent.angularSpeed = enemyRotationSpeed;

        activePlayer = FindAnyObjectByType<PlayerEntity>();
        playerPosition = activePlayer.transform;


        waitForPatrolCooldown = new WaitForSeconds(patrolCooldown);
    }

    private void Start()
    {
        StartCoroutine(WanderAround());
    }

    private IEnumerator WanderAround()
    {
        DetermineWanderDirections();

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

    private void DetermineWanderDirections()
    {
        allWanderDirections = new Vector3[] { transform.forward, -transform.forward, -transform.right, transform.right.normalized, transform.position };
        validPatrolIndexes = new();

        for (int i = 0; i < allWanderDirections.Length - 1; i++)
        {
            if (!Physics.Raycast(transform.position + Vector3.up, allWanderDirections[i], patrolDistance, invalidTravel))
            {
                validPatrolIndexes.Add(i);
            }
        }
    }

    private Vector3 GetRandomWanderDirection(bool useOriginIndex)
    {
        int randomDirectionIndex = useOriginIndex ? allWanderDirections.Length - 1 : validPatrolIndexes[Random.Range(0, validPatrolIndexes.Count - 1)];
        return allWanderDirections[randomDirectionIndex] * patrolDistance;
    }
}
