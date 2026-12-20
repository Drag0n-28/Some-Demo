using System;
using System.Xml;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Pan : MonoBehaviour
{
    private static readonly int CancelChargeHash = Animator.StringToHash("CancelCharge");
    private static readonly int ChargeHash = Animator.StringToHash("Charge");
    private static readonly int BonkHash = Animator.StringToHash("Bonk");
    private static readonly int MissHash = Animator.StringToHash("Miss");
    [SerializeField] AudioClip bonk;
    [SerializeField] AudioClip superBonk;
    private PlayerController controller;
    private AudioSource bonkSource;
    private Rigidbody playerRb;
    [SerializeField] float baseDamage;
    [SerializeField] float baseForce;
    private Animator anim;
    private bool isAttacking;
    private bool isCharged;
    public float charge;
    private InputAction primary;
    private InputAction secondary;
    [SerializeField] float attackDistance;
    RaycastHit hit;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        primary = InputManager.inputs["Attack"];
        secondary = InputManager.inputs["SecondaryAttack"];
        secondary.canceled += Secondary_canceled;
        secondary.performed += Secondary_performed;
        primary.performed += Attack;
        controller = GetComponentInParent<PlayerController>();
        playerRb = controller.GetComponent<Rigidbody>();
        bonkSource = GetComponentInChildren<AudioSource>();

    }

    void Secondary_canceled(InputAction.CallbackContext ctx)
    {
        if (charge > 4) { ChargedAttack(); } else { anim.SetTrigger(CancelChargeHash); charge = 0; Invoke(nameof(ResetCharge), 1f); }
    }
    void ResetCharge()
    {
        anim.ResetTrigger(CancelChargeHash);
    }
    void Secondary_performed(InputAction.CallbackContext ctx)
    {
        anim.SetTrigger(ChargeHash);

    }

    private void Update()
    {
        if (secondary.IsPressed())
        {
            charge = Mathf.Clamp(charge += Time.deltaTime, 0, 12);
        }
    }

    void DealDamage()
    {
        if (isAttacking)
        {
            anim.SetTrigger(BonkHash);
            if (isCharged)
            {
                Collider[] colliders = new Collider[10];
                Physics.OverlapSphereNonAlloc(hit.point, charge, colliders);
                foreach (Collider collider in colliders)
                {
                    if(collider != null)
                    {
                        if (collider.TryGetComponent(out Enemy _enemy))
                        {
                            _enemy.OnDamage(baseDamage * charge);
                            _enemy.Stun();
                        }
                        if (collider.TryGetComponent(out Rigidbody _rb))
                        {
                            _rb.AddExplosionForce(baseForce * charge * Mathf.Clamp(playerRb.linearVelocity.magnitude / 10, 1, 10), hit.point, charge, 0.1f, ForceMode.VelocityChange);
                            _rb.angularVelocity = Vector3.zero;
                        }
                    }
                }
                if(charge > 8)
                {
                    controller.Stun(4);
                }
                playerRb.AddExplosionForce(baseForce * charge * Mathf.Clamp(playerRb.linearVelocity.magnitude / 10, 1, 10), hit.point, charge, 0.1f, ForceMode.VelocityChange);
                bonkSource.clip = superBonk;
            }
            else
            {
                bonkSource.clip = bonk;
            }
            bonkSource.pitch = UnityEngine.Random.Range(0.7f, 1.3f);
            if(hit.collider.TryGetComponent(out Enemy enemy))
            {
                enemy.OnDamage(baseDamage);
                
                enemy.GetComponent<Rigidbody>().AddForce(baseForce * Mathf.Clamp(playerRb.linearVelocity.magnitude / 10, 1, 10) * -hit.normal, ForceMode.VelocityChange);
            }

            bonkSource.Play();
            isAttacking = false;
            isCharged = false;
        }
    }
    void ChargedAttack()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.currentResolution.width/2, Screen.currentResolution.height/2));
        if (Physics.Raycast(ray, out RaycastHit hitInfo, attackDistance))
        {
            isAttacking = true;
            isCharged = true;
            hit = hitInfo;
            anim.SetTrigger(BonkHash);
        }
        else if(charge > 4)
        {
            anim.SetTrigger(MissHash);
        }
            DealDamage();
        Debug.DrawRay(ray.origin, ray.direction, Color.red, 2);

        charge = 0;
    }
    void Attack (InputAction.CallbackContext ctx)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.currentResolution.width/2, Screen.currentResolution.height/2));
        if (Physics.Raycast(ray, out RaycastHit hitInfo, attackDistance))
        {
            isAttacking = true;
            hit = hitInfo;
            DealDamage();
        }
        else
        {
            anim.SetTrigger(MissHash);
        }

        Debug.DrawRay(ray.origin, ray.direction, Color.red, 2);
    }

    private void OnDestroy()
    {
        secondary.canceled -= Secondary_canceled;
        secondary.performed -= Secondary_performed;
        primary.performed -= Attack;
    }

}
