using System;
using System.Xml;
using UnityEngine;
using UnityEngine.InputSystem;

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
    public float power;
    private InputAction primary;
    private InputAction secondary;
    [SerializeField] float attackDistance;
    RaycastHit hit;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        primary = InputManager.inputs["Attack"];
        secondary = InputManager.inputs["SecondaryAttack"];
        secondary.canceled +=(ctx)=> { if (power > 4) { ChargedAttack(ctx); } else { anim.SetTrigger("CancelCharge"); } };
        primary.performed += Attack;
        controller = GetComponentInParent<PlayerController>();
        playerRb = controller.GetComponent<Rigidbody>();
        bonkSource = GetComponentInChildren<AudioSource>();
        
        secondary.performed += (ctx) => { anim.SetTrigger(ChargeHash); };
    }

    private void Update()
    {
        if (secondary.IsPressed())
        {
            power = Mathf.Clamp(power += Time.deltaTime, 0, 20);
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
                Physics.OverlapSphereNonAlloc(hit.point, 4, colliders);
                foreach (Collider collider in colliders)
                {
                    if(collider != null)
                    {
                        if (collider.TryGetComponent(out Enemy _enemy))
                        {
                            _enemy.Stun();
                        }
                        if (collider.TryGetComponent(out Rigidbody _rb))
                        {
                            _rb.AddExplosionForce(baseForce * power * Mathf.Clamp(playerRb.linearVelocity.magnitude / 10, 1, 10), hit.point, power, 0.1f, ForceMode.VelocityChange);
                        }
                    }
                }
                playerRb.AddExplosionForce(baseForce * power * Mathf.Clamp(playerRb.linearVelocity.magnitude / 10, 1, 10), hit.point, power, 0.1f, ForceMode.VelocityChange);
                bonkSource.clip = superBonk;
            }
            else
            {
                bonkSource.clip = bonk;
            }
            bonkSource.pitch = UnityEngine.Random.Range(0.7f, 1.3f);
            if(hit.collider.TryGetComponent(out Enemy enemy))
            {
                enemy.OnDamage(baseDamage * power);
                
                enemy.GetComponent<Rigidbody>().AddForce(-hit.normal * baseForce * Mathf.Clamp(playerRb.linearVelocity.magnitude / 10, 1, 10), ForceMode.VelocityChange);
            }

            bonkSource.Play();
            isAttacking = false;
            isCharged = false;
        }
    }
    void ChargedAttack(InputAction.CallbackContext ctx)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.currentResolution.width/2, Screen.currentResolution.height/2));
        if (Physics.Raycast(ray, out RaycastHit hitInfo, attackDistance))
        {
            isAttacking = true;
            isCharged = true;
            hit = hitInfo;
            anim.SetTrigger(BonkHash);
        }
        else if(power > 4)
        {
            anim.SetTrigger(MissHash);
        }
            DealDamage();
        Debug.DrawRay(ray.origin, ray.direction, Color.red, 2);

        power = 1;
    }
    void Attack (InputAction.CallbackContext ctx)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.currentResolution.width/2, Screen.currentResolution.height/2));
        if (Physics.Raycast(ray, out RaycastHit hitInfo, attackDistance))
        {
            isAttacking = true;
            hit = hitInfo;
        }
        else
        {
            anim.SetTrigger(MissHash);
        }

        DealDamage();
        Debug.DrawRay(ray.origin, ray.direction, Color.red, 2);
    }

    private void OnTriggerEnter(Collider other)
    {
        
    }


}
