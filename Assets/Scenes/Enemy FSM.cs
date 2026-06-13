using UnityEngine;
using UnityEngine.AI;
using static NewMonoBehaviourScript1;

public class EnemyFSM : MonoBehaviour
{
    public EnemyState currentState;

    public Transform player;

    public float chaseDistance = 10f;
    public float attackDistance = 2f;

    private NavMeshAgent agent;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        currentState = EnemyState.patrol;

    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case EnemyState.patrol:
                Patrol();
                if (distance < chaseDistance)
                {
                    currentState = EnemyState.chase;

                }

                break;

            case EnemyState.chase:

                Chase();
                if (distance < attackDistance)
                {
                    currentState = EnemyState.attack;
                }

                if (distance > chaseDistance)
                {
                    currentState = EnemyState.patrol;
                }

                break;

            case EnemyState.attack:
                Attack();

                if (distance > attackDistance)
                {
                    currentState = EnemyState.chase;
                }

                break;

        }
    }

    void Patrol()
    {
        agent.isStopped = false;
    }

    void Chase()
    {
        agent.SetDestination(player.position);
    }

    void Attack()
    {
        agent.isStopped = true;

        Debug.Log("Enemy attack");
    }
}
