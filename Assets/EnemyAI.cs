using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;

    public float speed = 5f;
    public float detectionDistance = 15f;

    CharacterController controller;
    Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        animator.SetFloat("Speed", 1f);

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < detectionDistance)
        {
            ChasePlayer();
        }
    }

    void ChasePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction.magnitude > 0.1f)
            transform.rotation = Quaternion.LookRotation(direction);

        Vector3 move = direction.normalized * speed;

        controller.Move(move * Time.deltaTime);
    }
}