using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public float health = 100f;
    PlayerController controller;
    Rigidbody rb;
    private NavMeshAgent navMeshAgent;
    [SerializeField] float angle;
    private bool isAttacking;
    private bool isStunned;
    private float attackingResetCD;
    private float attackCD;
    [SerializeField, Range(0.01f, 10)] float step;

    private void Awake()
    {
        controller = FindAnyObjectByType<PlayerController>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (health > 0 && !isStunned)
        {
            if (attackingResetCD > 0)
            {
                attackingResetCD -= Time.deltaTime;
            }
            else if (isAttacking)
            {
                isAttacking = false;
            }
            for (float i = 0; i < Mathf.PI; i += step)
            {
                Vector3 dir = transform.TransformDirection(new Vector3(Mathf.Cos(i) * angle, 0, 1 + Mathf.Cos(i)));
                if (Physics.Raycast(transform.position, dir, out RaycastHit hitInfo))
                {
                    if (hitInfo.collider.TryGetComponent(out PlayerController _controller))
                    {
                        attackingResetCD = 10;
                        isAttacking = true;
                    }
                }
                Debug.DrawRay(transform.position, dir, Color.yellow);

                if (isAttacking)
                {
                    navMeshAgent.SetDestination(controller.transform.position);
                }


            }

            rb.AddForce(-rb.linearVelocity, ForceMode.Acceleration);
        }
    }
    public void Stun()
    {
        navMeshAgent.enabled = false;
        isStunned = true;
        rb.constraints = RigidbodyConstraints.None;
        Invoke(nameof(Restore), 10f);
    }
    public void OnDamage(float count)
    {
        health -= count;
        if (count > 30)
        {
            Stun();
        }
        if (health <= 0)
        {
            rb.constraints = RigidbodyConstraints.None;
            navMeshAgent.enabled = false;
            Invoke(nameof(DestroySelf), 10f);
        }
        else
        {
            isAttacking = true;
        }
    }
    void DestroySelf()
    {
        Destroy(gameObject);
    }

    void Restore()
    {
        if (health > 0)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, 0);
            navMeshAgent.enabled = true;
            isStunned = false;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if(health > 0 && !isStunned)
        {
            if (attackCD <= 0)
            {
                if (collision.collider.TryGetComponent(out PlayerController prey))
                {
                    prey.OnDamage(Random.Range(5, 7), transform.position);
                    attackCD = 1;
                }
            }
            else
            {
                attackCD -= Time.deltaTime;
            }
        }
    }
}
