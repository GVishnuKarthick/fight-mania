using System.Collections;
using UnityEngine;

public class FightingController : MonoBehaviour
{
    [Header("Player Movement")]
    public float movementSpeed = 1f;
    public float rotationSpeed = 10f;
    private CharacterController characterController;
    private Animator animator;

    [Header("Player Fight")]
    public float attackCooldown = 0.5f;
    public int attackDamages = 5;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    private float lastAttackTime;
    public float attackRadius = 2.2f;
    public Transform[] opponents;
    public float dodgeDistance = 2f;

    [Header("Effects and Sound")]
    public ParticleSystem attack1Effect;
    public ParticleSystem attack2Effect;
    public ParticleSystem attack3Effect;
    public ParticleSystem attack4Effect;
    
    [Header("Health")]
    public int maxHealth=100;
    public int currentHealth;
    public HealthBar healthBar;

    public AudioClip[] hitSounds;

    void Awake()
    {
        currentHealth=maxHealth;
        healthBar.GiveFullHealth(currentHealth);
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        PerformMovement();
        PerformDodgeFront();

        if (Input.GetKeyDown(KeyCode.Alpha1)) PerformAttack(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) PerformAttack(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) PerformAttack(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) PerformAttack(3);
    }

    void PerformMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(-verticalInput, 0f, horizontalInput);

        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            animator.SetBool("Walking", true);
        }
        else
        {
            animator.SetBool("Walking", false);
        }

        characterController.Move(movement * movementSpeed * Time.deltaTime);
    }

    void PerformAttack(int attackIndex)
    {
        if (Time.time - lastAttackTime > attackCooldown)
        {
            animator.Play(attackAnimations[attackIndex]);
            lastAttackTime = Time.time;

            foreach (Transform opponent in opponents)
            {
                if (opponent == null) continue;

                float distance = Vector2.Distance(
                    new Vector2(transform.position.x, transform.position.z),
                    new Vector2(opponent.position.x, opponent.position.z)
                );

                if (distance < attackRadius)
                {
                    OpponentAI opponentAI = opponent.GetComponent<OpponentAI>();
                    if (opponentAI != null)
                    {
                        opponentAI.StartCoroutine(opponentAI.PlayHitDamageAnimation(attackDamages));
                    }
                }
            }

            Debug.Log($"Performed attack {attackIndex + 1} dealing {attackDamages} damage");
        }
        else
        {
            Debug.Log("Attack on cooldown.");
        }
    }

    public IEnumerator PlayHitDamageAnimation(int takeDamage)
    {
        yield return new WaitForSeconds(0.5f);

        if(hitSounds!=null && hitSounds.Length>0){
            int randomIndex=Random.Range(0,hitSounds.Length);
            AudioSource.PlayClipAtPoint(hitSounds[randomIndex],transform.position);
        }
        currentHealth -= takeDamage;
        healthBar.SetHealth(currentHealth);
        if(currentHealth<=0){
            Die();
        }
        animator.Play("HitDamageAnimation");
    }
    void Die(){
        Debug.Log("Player Died");
    }

    public void Attack1Effect() => attack1Effect?.Play();
    public void Attack2Effect() => attack2Effect?.Play();
    public void Attack3Effect() => attack3Effect?.Play();
    public void Attack4Effect() => attack4Effect?.Play();

    void PerformDodgeFront()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            animator.Play("DodgeFrontAnimation");
            Vector3 dodgeDirection = transform.forward * dodgeDistance;
            characterController.Move(dodgeDirection);
        }
    }
}
